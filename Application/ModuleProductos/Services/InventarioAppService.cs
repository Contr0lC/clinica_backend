using Infrastructure.Data.Enums;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleProductos.Models;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Interfaces.Productos;
using Infrastructure.Data.Interfaces.Catalogo;

namespace Application.ModuleProductos.Services
{
    public class InventarioAppService
    {
        private readonly IInventarioRepository _inventarioRepository;
        private readonly IProductoFichaRepository _fichaRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IUserAccessOperations _userAccess;

        public InventarioAppService(
            IInventarioRepository inventarioRepository,
            IProductoFichaRepository fichaRepository,
            ICategoriaRepository categoriaRepository,
            IUserAccessOperations userAccess)
        {
            _inventarioRepository = inventarioRepository;
            _fichaRepository = fichaRepository;
            _categoriaRepository = categoriaRepository;
            _userAccess = userAccess;
        }

        public async Task<ApiResult<InventarioDto>> CreateAsync(CreateInventarioModel request)
        {
            if (!Enum.TryParse<InventarioTipoEnum>(request.Tipo, true, out var tipo))
                throw new BusinessRuleViolationException("Tipo de inventario inválido. Use: GENERAL, ESPECIFICO o RECONTEO.");

            if (tipo == InventarioTipoEnum.ESPECIFICO && !request.CategoriaId.HasValue)
                throw new BusinessRuleViolationException("Para inventario específico debe seleccionar una categoría.");

            if (tipo == InventarioTipoEnum.RECONTEO && !request.InventarioOrigenId.HasValue)
                throw new BusinessRuleViolationException("Para reconteo debe seleccionar el inventario origen.");

            var prefix = "INV" + DateTime.Now.Year.ToString().Substring(2);
            var secuencial = await _inventarioRepository.GetNextSequentialAsync(prefix);
            var codigo = $"{prefix}{secuencial:D6}";

            var inventario = new InventarioEntity
            {
                Codigo = codigo,
                Tipo = tipo,
                Estado = InventarioEstadoEnum.GENERADO,
                CategoriaId = tipo == InventarioTipoEnum.ESPECIFICO ? request.CategoriaId : null,
                InventarioOrigenId = tipo == InventarioTipoEnum.RECONTEO ? request.InventarioOrigenId : null,
                Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim(),
                Detalles = new List<InventarioDetalleEntity>()
            };

            if (tipo == InventarioTipoEnum.RECONTEO)
            {
                var origen = await _inventarioRepository.GetByIdWithDetallesAsync(request.InventarioOrigenId!.Value);
                if (origen == null)
                    throw new NotFoundException("Inventario origen");

                foreach (var detalleOrigen in origen.Detalles)
                {
                    inventario.Detalles.Add(new InventarioDetalleEntity
                    {
                        ProductoFichaId = detalleOrigen.ProductoFichaId,
                        StockSistema = detalleOrigen.StockSistema,
                        ConteoFisico = null,
                        Diferencia = 0,
                        Observaciones = null
                    });
                }
            }
            else
            {
                var fichasQuery = new PagedRequest<string> { Page = 1, PageSize = 99999 };
                var fichas = await _fichaRepository.GetPagedAsync(fichasQuery);

                var fichasFiltradas = fichas.Items.AsEnumerable();

                if (tipo == InventarioTipoEnum.ESPECIFICO && request.CategoriaId.HasValue)
                {
                    fichasFiltradas = fichasFiltradas.Where(f => f.Producto?.CategoriaId == request.CategoriaId.Value);
                }

                foreach (var ficha in fichasFiltradas)
                {
                    inventario.Detalles.Add(new InventarioDetalleEntity
                    {
                        ProductoFichaId = ficha.Id,
                        StockSistema = ficha.CantidadTotal,
                        ConteoFisico = null,
                        Diferencia = 0,
                        Observaciones = null
                    });
                }
            }

            if (inventario.Detalles.Count == 0)
                throw new BusinessRuleViolationException("No se encontraron fichas de producto para generar el inventario.");

            _userAccess.SetAudit(inventario, AuditOperation.Add);
            await _inventarioRepository.AddAsync(inventario);

            var created = await _inventarioRepository.GetByIdWithDetallesAsync(inventario.Id);
            return new ApiResult<InventarioDto>(201, MapToDto(created!), "Inventario generado exitosamente");
        }

        public async Task<ApiResult<PagedResult<InventarioListItemDto>>> GetPagedAsync(PagedRequest<string> request)
        {
            var page = await _inventarioRepository.GetPagedAsync(request);
            var result = new PagedResult<InventarioListItemDto>
            {
                Items = page.Items.Select(MapToListItemDto).ToList(),
                Total = page.Total,
                Page = page.Page,
                PageSize = page.PageSize
            };
            return new ApiResult<PagedResult<InventarioListItemDto>>(200, result, "Inventarios");
        }

        public async Task<ApiResult<InventarioDto>> GetByIdAsync(long id)
        {
            var inventario = await _inventarioRepository.GetByIdWithDetallesAsync(id);
            if (inventario == null)
                throw new NotFoundException("Inventario");

            return new ApiResult<InventarioDto>(200, MapToDto(inventario), "Inventario encontrado");
        }

        public async Task<ApiResult> UpdateDetalleConteoAsync(long detalleId, UpdateInventarioDetalleConteoModel request)
        {
            var detalle = await _inventarioRepository.GetDetalleByIdAsync(detalleId);
            if (detalle == null)
                throw new NotFoundException("Detalle de inventario");

            detalle.ConteoFisico = request.ConteoFisico;
            detalle.Diferencia = request.ConteoFisico.HasValue ? request.ConteoFisico.Value - detalle.StockSistema : 0;
            detalle.Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? detalle.Observaciones : request.Observaciones.Trim();

            await _inventarioRepository.UpdateDetalleAsync(detalle);

            var inventario = await _inventarioRepository.GetByIdAsync(detalle.InventarioId);
            if (inventario != null && inventario.Estado == InventarioEstadoEnum.GENERADO)
            {
                inventario.Estado = InventarioEstadoEnum.EN_PROCESO;
                await _inventarioRepository.UpdateAsync(inventario);
            }

            return new ApiResult(200, "Conteo actualizado");
        }

        public async Task<ApiResult> UpdateDetallesConteoMasivoAsync(UpdateInventarioDetallesConteoMasivoModel request)
        {
            if (request.Detalles.Count == 0)
                throw new BusinessRuleViolationException("No hay detalles para actualizar.");

            var entidades = new List<InventarioDetalleEntity>();
            long? inventarioId = null;

            foreach (var item in request.Detalles)
            {
                var detalle = await _inventarioRepository.GetDetalleByIdAsync(item.Id);
                if (detalle == null) continue;

                inventarioId ??= detalle.InventarioId;

                detalle.ConteoFisico = item.ConteoFisico;
                detalle.Diferencia = item.ConteoFisico.HasValue ? item.ConteoFisico.Value - detalle.StockSistema : 0;
                detalle.Observaciones = string.IsNullOrWhiteSpace(item.Observaciones) ? detalle.Observaciones : item.Observaciones?.Trim();

                entidades.Add(detalle);
            }

            await _inventarioRepository.UpdateDetallesRangeAsync(entidades);

            if (inventarioId.HasValue)
            {
                var inventario = await _inventarioRepository.GetByIdAsync(inventarioId.Value);
                if (inventario != null && inventario.Estado == InventarioEstadoEnum.GENERADO)
                {
                    inventario.Estado = InventarioEstadoEnum.EN_PROCESO;
                    await _inventarioRepository.UpdateAsync(inventario);
                }
            }

            return new ApiResult(200, $"{entidades.Count} conteos actualizados");
        }

        public async Task<ApiResult> CerrarInventarioAsync(long id)
        {
            var inventario = await _inventarioRepository.GetByIdWithDetallesAsync(id);
            if (inventario == null)
                throw new NotFoundException("Inventario");

            if (inventario.Estado == InventarioEstadoEnum.CERRADO)
                throw new BusinessRuleViolationException("El inventario ya está cerrado.");

            var sinConteo = inventario.Detalles.Count(d => !d.ConteoFisico.HasValue);
            if (sinConteo > 0)
                throw new BusinessRuleViolationException($"Hay {sinConteo} ficha(s) sin conteo físico. Complete todos los conteos antes de cerrar.");

            var user = _userAccess.GetCurrentUser();
            var usuarioNombre = string.IsNullOrWhiteSpace(user.Names) ? "Usuario Sistema" : user.Names;

            foreach (var detalle in inventario.Detalles.Where(d => d.Diferencia != 0))
            {
                var ficha = await _fichaRepository.GetByIdAsync(detalle.ProductoFichaId);
                if (ficha != null)
                {
                    var cantidadAnterior = ficha.CantidadTotal;
                    ficha.CantidadTotal = detalle.ConteoFisico!.Value;
                    await _fichaRepository.UpdateAsync(ficha);

                    var tracking = new ProductoFichaTrackingEntity
                    {
                        ProductoFichaId = ficha.Id,
                        Operacion = ProductoFichaTrackingOperationEnum.AJUSTE,
                        Cantidad = Math.Abs(detalle.Diferencia),
                        CantidadAnterior = cantidadAnterior,
                        CantidadNueva = ficha.CantidadTotal,
                        FechaOperacion = DateTime.Now,
                        UsuarioId = user.Id,
                        UsuarioNombre = usuarioNombre,
                        Notas = $"Ajuste por cierre de inventario {inventario.Codigo}"
                    };
                    await _fichaRepository.AddTrackingAsync(tracking);
                }
            }

            var entity = await _inventarioRepository.GetByIdAsync(id);
            if (entity == null)
                throw new NotFoundException("Inventario");

            entity.Estado = InventarioEstadoEnum.CERRADO;
            await _inventarioRepository.UpdateAsync(entity);

            return new ApiResult(200, "Inventario cerrado y fichas sincronizadas exitosamente");
        }

        public async Task<ApiResult> DeleteAsync(long id)
        {
            var inventario = await _inventarioRepository.GetByIdAsync(id);
            if (inventario == null)
                throw new NotFoundException("Inventario");

            if (inventario.Estado == InventarioEstadoEnum.CERRADO)
                throw new BusinessRuleViolationException("No se puede eliminar un inventario cerrado.");

            await _inventarioRepository.DeleteAsync(id);
            return new ApiResult(200, "Inventario eliminado");
        }

        private static InventarioDto MapToDto(InventarioEntity entity)
        {
            var detalles = entity.Detalles?.Select(MapDetalleToDto).ToList() ?? [];
            return new InventarioDto
            {
                Id = entity.Id,
                Codigo = entity.Codigo,
                Tipo = entity.Tipo.ToString(),
                Estado = entity.Estado.ToString(),
                CategoriaId = entity.CategoriaId,
                CategoriaNombre = entity.Categoria?.Nombre ?? "",
                InventarioOrigenId = entity.InventarioOrigenId,
                InventarioOrigenCodigo = entity.InventarioOrigen?.Codigo,
                Observaciones = entity.Observaciones,
                TotalDetalles = detalles.Count,
                TotalContados = detalles.Count(d => d.ConteoFisico.HasValue),
                TotalConDiferencia = detalles.Count(d => d.Diferencia != 0),
                FechaHoraCreacion = entity.FechaHoraCreacion,
                Detalles = detalles
            };
        }

        private static InventarioDetalleDto MapDetalleToDto(InventarioDetalleEntity d)
        {
            var comparacion = !d.ConteoFisico.HasValue ? "—"
                : d.ConteoFisico.Value == d.StockSistema ? "="
                : d.ConteoFisico.Value < d.StockSistema ? "<"
                : ">";

            return new InventarioDetalleDto
            {
                Id = d.Id,
                InventarioId = d.InventarioId,
                ProductoFichaId = d.ProductoFichaId,
                CodigoFicha = d.ProductoFicha?.Codigo ?? "",
                ProductoNombre = d.ProductoFicha?.Producto?.Nombre ?? "",
                ProveedorRazonSocial = d.ProductoFicha?.Proveedor?.RazonSocial ?? "",
                StockSistema = d.StockSistema,
                ConteoFisico = d.ConteoFisico,
                Diferencia = d.Diferencia,
                Comparacion = comparacion,
                Observaciones = d.Observaciones
            };
        }

        private static InventarioListItemDto MapToListItemDto(InventarioEntity entity)
        {
            return new InventarioListItemDto
            {
                Id = entity.Id,
                Codigo = entity.Codigo,
                Tipo = entity.Tipo.ToString(),
                Estado = entity.Estado.ToString(),
                CategoriaNombre = entity.Categoria?.Nombre ?? "",
                Observaciones = entity.Observaciones,
                FechaHoraCreacion = entity.FechaHoraCreacion
            };
        }
    }
}
