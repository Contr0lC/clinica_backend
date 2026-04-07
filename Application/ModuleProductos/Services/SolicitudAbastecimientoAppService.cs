using System.Net;
using Application.Common.Responses;
using Application.ModuleProductos.Models;
using Infrastructure.Common.Exceptions;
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
                SolicitanteNombre = string.IsNullOrWhiteSpace(user.Names) ? "Usuario" : user.Names,
                ProveedorRazonSocial = proveedor.RazonSocial,
                ProductoNombre = ficha.Producto?.Nombre ?? "",
                CodigoFicha = ficha.Codigo,
                StockAlMomento = ficha.CantidadTotal,
                CorreoEnviado = false
            };

            var saved = await _repository.AddAsync(entity);

            var toEmail = proveedor.CorreoElectronico?.Trim();
            if (!string.IsNullOrWhiteSpace(toEmail))
            {
                var subject = $"Solicitud de abastecimiento — {ficha.Codigo}";
                var html = BuildSupplierEmailHtml(
                    proveedor.RazonSocial,
                    ficha.Codigo,
                    ficha.Producto?.Nombre ?? "",
                    entity.SolicitanteNombre,
                    request.FechaEntregaSolicitada,
                    request.CantidadSolicitada,
                    ficha.CantidadTotal);

                var sent = await _emailSender.SendHtmlAsync(toEmail, subject, html);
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

        private static string BuildSupplierEmailHtml(
            string proveedorRazonSocial,
            string codigoFicha,
            string productoNombre,
            string solicitanteNombre,
            DateTime fechaEntregaSolicitada,
            int cantidadSolicitada,
            int stockActual)
        {
            string E(string? v) => WebUtility.HtmlEncode(v ?? "");

            var fechaStr = fechaEntregaSolicitada.ToString("dd/MM/yyyy");

            return $@"<!DOCTYPE html>
                <html><head><meta charset=""utf-8"" /></head>
                <body style=""font-family:Segoe UI,Arial,sans-serif;font-size:14px;color:#0f172a;line-height:1.5;background:#f8fafc;padding:24px;"">
                <div style=""max-width:640px;margin:0 auto;background:#fff;border:1px solid #e2e8f0;padding:28px;"">
                    <h1 style=""font-size:18px;margin:0 0 8px;color:#0f172a;text-transform:uppercase;letter-spacing:.06em;"">Solicitud de abastecimiento</h1>
                    <p style=""margin:0 0 20px;color:#64748b;font-size:12px;"">Clínica Dermatológica — notificación automática</p>
                    <p>Estimado proveedor <strong>{E(proveedorRazonSocial)}</strong>,</p>
                    <p>Por medio del presente solicitamos abastecimiento con los siguientes datos:</p>
                    <table style=""width:100%;border-collapse:collapse;margin:16px 0;font-size:13px;"">
                    <tr><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;color:#64748b;width:40%;"">Código de ficha</td><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;""><strong>{E(codigoFicha)}</strong></td></tr>
                    <tr><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;color:#64748b;"">Producto</td><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;"">{E(productoNombre)}</td></tr>
                    <tr><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;color:#64748b;"">Stock actual (ref.)</td><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;"">{stockActual} und.</td></tr>
                    <tr><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;color:#64748b;"">Cantidad solicitada</td><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;""><strong>{cantidadSolicitada} unidades</strong></td></tr>
                    <tr><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;color:#64748b;"">Fecha de entrega deseada</td><td style=""padding:8px 0;border-bottom:1px solid #e2e8f0;""><strong>{fechaStr}</strong></td></tr>
                    <tr><td style=""padding:8px 0;color:#64748b;"">Solicitante</td><td style=""padding:8px 0;"">{E(solicitanteNombre)}</td></tr>
                    </table>
                    <p style=""margin-top:20px;font-size:12px;color:#64748b;"">Quedamos atentos a su confirmación de disponibilidad, cantidad definitiva y condiciones de entrega.</p>
                    <p style=""margin-top:24px;font-size:11px;color:#94a3b8;"">Este mensaje fue generado por el sistema. No responda a este correo si no es la política de su organización.</p>
                </div>
                </body></html>";
        }
    }
}
