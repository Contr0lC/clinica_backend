using System.Globalization;
using Application.Common.Responses;
using Application.ModuleProductos.Email;
using Application.ModuleProductos.Models;
using Infrastructure.Common.Exceptions;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Interfaces.Productos;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Mail;

namespace Application.ModuleProductos.Services
{
    public class SolicitudAbastecimientoAppService
    {
        private readonly ISolicitudAbastecimientoRepository _repository;
        private readonly IProductoFichaRepository _fichaRepository;
        private readonly IUserAccessOperations _userAccess;
        private readonly IEmailSender _emailSender;

        public SolicitudAbastecimientoAppService(
            ISolicitudAbastecimientoRepository repository,
            IProductoFichaRepository fichaRepository,
            IUserAccessOperations userAccess,
            IEmailSender emailSender)
        {
            _repository = repository;
            _fichaRepository = fichaRepository;
            _userAccess = userAccess;
            _emailSender = emailSender;
        }

        public async Task<ApiResult<List<SolicitudAbastecimientoDto>>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            var dtos = items.Select(MapToDto).ToList();
            return new ApiResult<List<SolicitudAbastecimientoDto>>(200, dtos, "Solicitudes de abastecimiento");
        }

        public async Task<ApiResult<SolicitudAbastecimientoDto>> CreateAsync(CreateSolicitudAbastecimientoModel request)
        {
            if (request.CantidadSolicitada < 1)
                throw new BusinessRuleViolationException("La cantidad solicitada debe ser al menos 1.");

            var ficha = await _fichaRepository.GetByIdAsync(request.ProductoFichaId);
            if (ficha == null)
                throw new NotFoundException("Ficha de producto");

            var proveedor = ficha.Proveedor;
            if (proveedor == null)
                throw new BusinessRuleViolationException("La ficha no tiene proveedor asociado.");

            var user = _userAccess.GetCurrentUser();

            var entity = new ProductoFichaSolicitudAbastecimientoEntity
            {
                ProductoFichaId = request.ProductoFichaId,
                FechaEntregaSolicitada = request.FechaEntregaSolicitada,
                CantidadSolicitada = request.CantidadSolicitada,
                SolicitanteNombre = FormatearNombreSolicitante(user.Names),
                ProveedorRazonSocial = proveedor.RazonSocial,
                ProductoNombre = ficha.Producto?.Nombre ?? "",
                CodigoFicha = ficha.Codigo,
                StockAlMomento = ficha.CantidadTotal,
                CorreoEnviado = false,
                Activo = true
            };

            var saved = await _repository.AddAsync(entity);

            var toEmail = proveedor.CorreoElectronico?.Trim();
            if (!string.IsNullOrWhiteSpace(toEmail))
            {
                var sent = await TrySendSolicitudEmailAsync(proveedor, saved, false);
                if (sent)
                    await _repository.UpdateCorreoEnviadoAsync(saved.Id, true);
                saved.CorreoEnviado = sent;
            }

            var dto = MapToDto(saved);
            var message = saved.CorreoEnviado
                ? "Solicitud registrada y correo enviado al proveedor"
                : string.IsNullOrWhiteSpace(toEmail)
                    ? "Solicitud registrada (proveedor sin correo; no se envió notificación)"
                    : "Solicitud registrada (el correo no pudo enviarse; revise configuración SMTP)";

            return new ApiResult<SolicitudAbastecimientoDto>(201, dto, message);
        }

        public async Task<ApiResult<SolicitudAbastecimientoDto>> ReenviarCorreoAsync(long solicitudId)
        {
            var solicitud = await _repository.GetByIdAsync(solicitudId);
            if (solicitud == null)
                throw new NotFoundException("Solicitud de abastecimiento");

            if (solicitud.CorreoEnviado)
                throw new BusinessRuleViolationException("El correo de esta solicitud ya fue enviado.");

            var ficha = await _fichaRepository.GetByIdAsync(solicitud.ProductoFichaId);
            if (ficha == null)
                throw new NotFoundException("Ficha de producto");

            var proveedor = ficha.Proveedor;
            if (proveedor == null)
                throw new BusinessRuleViolationException("La ficha no tiene proveedor asociado.");

            if (string.IsNullOrWhiteSpace(proveedor.CorreoElectronico?.Trim()))
                throw new BusinessRuleViolationException("El proveedor no tiene correo configurado.");

            var sent = await TrySendSolicitudEmailAsync(proveedor, solicitud, false);
            if (!sent)
                throw new BusinessRuleViolationException("No se pudo enviar el correo. Revise la configuración SMTP.");

            await _repository.UpdateCorreoEnviadoAsync(solicitudId, true);
            solicitud.CorreoEnviado = true;
            return new ApiResult<SolicitudAbastecimientoDto>(200, MapToDto(solicitud), "Correo enviado al proveedor.");
        }

        public async Task<ApiResult<SolicitudAbastecimientoDto>> EnviarRecordatorioCorreoAsync(long solicitudId)
        {
            var solicitud = await _repository.GetByIdAsync(solicitudId);
            if (solicitud == null)
                throw new NotFoundException("Solicitud de abastecimiento");

            if (!solicitud.CorreoEnviado)
                throw new BusinessRuleViolationException("Solo puede enviarse recordatorio si el correo ya fue enviado.");

            if (solicitud.FechaEntregaSolicitada.Date < DateTime.Today)
                throw new BusinessRuleViolationException("La fecha de entrega solicitada ya venció; use solicitud manual para una nueva petición.");

            var ficha = await _fichaRepository.GetByIdAsync(solicitud.ProductoFichaId);
            if (ficha == null)
                throw new NotFoundException("Ficha de producto");

            var proveedor = ficha.Proveedor;
            if (proveedor == null)
                throw new BusinessRuleViolationException("La ficha no tiene proveedor asociado.");

            if (string.IsNullOrWhiteSpace(proveedor.CorreoElectronico?.Trim()))
                throw new BusinessRuleViolationException("El proveedor no tiene correo configurado.");

            var sent = await TrySendSolicitudEmailAsync(proveedor, solicitud, true);
            if (!sent)
                throw new BusinessRuleViolationException("No se pudo enviar el recordatorio. Revise la configuración SMTP.");

            return new ApiResult<SolicitudAbastecimientoDto>(200, MapToDto(solicitud), "Recordatorio enviado al proveedor.");
        }

        private static string FormatearNombreSolicitante(string? names)
        {
            if (string.IsNullOrWhiteSpace(names))
                return "Usuario";
            var trimmed = names.Trim();
            try
            {
                var ti = CultureInfo.GetCultureInfo("es-ES").TextInfo;
                return ti.ToTitleCase(trimmed.ToLowerInvariant());
            }
            catch
            {
                return trimmed;
            }
        }

        private async Task<bool> TrySendSolicitudEmailAsync(
            ProveedorEntity proveedor,
            ProductoFichaSolicitudAbastecimientoEntity solicitud,
            bool esRecordatorio)
        {
            var toEmail = proveedor.CorreoElectronico?.Trim();
            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            var subject = esRecordatorio
                ? $"[Recordatorio] Solicitud de abastecimiento — {solicitud.ProductoNombre}"
                : $"Solicitud de abastecimiento — {solicitud.ProductoNombre}";

            var html = SolicitudAbastecimientoEmailHtml.Build(new SolicitudAbastecimientoEmailContent(
                proveedor.RazonSocial,
                solicitud.ProductoNombre,
                solicitud.SolicitanteNombre,
                solicitud.FechaEntregaSolicitada,
                solicitud.CantidadSolicitada,
                esRecordatorio));

            return await _emailSender.SendHtmlAsync(toEmail, subject, html);
        }

        private static SolicitudAbastecimientoDto MapToDto(ProductoFichaSolicitudAbastecimientoEntity s)
        {
            return new SolicitudAbastecimientoDto
            {
                Id = s.Id,
                ProductoFichaId = s.ProductoFichaId,
                CodigoFicha = s.CodigoFicha,
                ProductoNombre = s.ProductoNombre,
                ProveedorRazonSocial = s.ProveedorRazonSocial,
                SolicitanteNombre = s.SolicitanteNombre,
                FechaRegistro = s.FechaHoraCreacion,
                FechaEntregaSolicitada = s.FechaEntregaSolicitada,
                CantidadSolicitada = s.CantidadSolicitada,
                StockAlMomento = s.StockAlMomento,
                CorreoEnviado = s.CorreoEnviado
            };
        }
    }
}
