using Application.Common.Models;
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
    public class ProductoFichaAppService
    {
        private readonly IProductoFichaRepository _fichaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IProveedorRepository _proveedorRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IUserAccessOperations _userAccess;

        public ProductoFichaAppService(
            IProductoFichaRepository fichaRepository,
            IProductoRepository productoRepository,
            IProveedorRepository proveedorRepository,
            ICategoriaRepository categoriaRepository,
            IUserAccessOperations userAccess)
        {
            _fichaRepository = fichaRepository;
            _productoRepository = productoRepository;
            _proveedorRepository = proveedorRepository;
            _categoriaRepository = categoriaRepository;
            _userAccess = userAccess;
        }

        public async Task<ApiResult<GetNextSequentialModel>> GetNextSequentialAsync(long categoriaId)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(categoriaId);
            if (categoria == null)
                throw new NotFoundException("Categoría");

            var anna = DateTime.Now.Year.ToString().Substring(2);
            var secuencial = await _fichaRepository.GetNextSequentialAsync(categoria.Codigo + anna);
            
            return new ApiResult<GetNextSequentialModel>(200, new GetNextSequentialModel { Secuencial = secuencial }, "Próximo secuencial");
        }

        public async Task<ApiResult<ProductoFichaDto>> CreateAsync(CreateProductoFichaModel request)
        {
            var producto = await _productoRepository.GetByIdAsync(request.ProductoId);
            if (producto == null)
                throw new NotFoundException("Producto");

            var categoria = await _categoriaRepository.GetByIdAsync(producto.CategoriaId);
            if (categoria == null)
                throw new NotFoundException("Categoría");

            var proveedor = await _proveedorRepository.GetByIdAsync(request.ProveedorId);
            if (proveedor == null)
                throw new NotFoundException("Proveedor");

            var anna = DateTime.Now.Year.ToString().Substring(2);
            var secuencial = await _fichaRepository.GetNextSequentialAsync(categoria.Codigo + anna);
            var codigo = $"{categoria.Codigo}{anna}{secuencial:D6}";

            var ficha = new ProductoFichaEntity
            {
                Codigo = codigo,
                ProductoId = request.ProductoId,
                ProveedorId = request.ProveedorId,
                CostoUnitario = request.CostoUnitario,
                CantidadTotal = request.Cantidad,
                Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim(),
                Lotes = new List<ProductoFichaLoteEntity>()
            };

            var lote = new ProductoFichaLoteEntity
            {
                NumeroLote = request.NumeroLote.Trim(),
                CantidadInicial = request.Cantidad,
                CantidadActual = request.Cantidad,
                FechaVencimiento = request.FechaVencimiento,
                CostoUnitario = request.CostoUnitario,
                Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim()
            };
            ficha.Lotes.Add(lote);

            _userAccess.SetAudit(ficha, AuditOperation.Add);
            await _fichaRepository.AddAsync(ficha);
            
            return new ApiResult<ProductoFichaDto>(201, MapToDto(ficha), "Ficha de producto creada");
        }

        public async Task<ApiResult<ProductoFichaDto>> GetByIdAsync(long id)
        {
            var ficha = await _fichaRepository.GetByIdAsync(id);
            if (ficha == null)
                throw new NotFoundException("Ficha de producto");

            return new ApiResult<ProductoFichaDto>(200, MapToDto(ficha), "Ficha encontrada");
        }

        public async Task<ApiResult<PagedResult<ProductoFichaDto>>> GetPagedAsync(PagedRequest<TextSearchFilter> request)
        {
            var repoRequest = new PagedRequest<string>
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Filter = request.Filter?.Search?.Trim()
            };
            var page = await _fichaRepository.GetPagedAsync(repoRequest);
            var result = new PagedResult<ProductoFichaDto>
            {
                Items = page.Items.Select(MapToDto).ToList(),
                Total = page.Total,
                Page = page.Page,
                PageSize = page.PageSize
            };
            return new ApiResult<PagedResult<ProductoFichaDto>>(200, result, "Fichas de producto");
        }

        public async Task<ApiResult> UpdateAsync(UpdateProductoFichaModel request)
        {
            var ficha = await _fichaRepository.GetByIdAsync(request.Id);
            if (ficha == null)
                throw new NotFoundException("Ficha de producto");

            ficha.CostoUnitario = request.CostoUnitario;
            ficha.Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim();

            await _fichaRepository.UpdateAsync(ficha);
            return new ApiResult(200, "Ficha actualizada");
        }

        public async Task<ApiResult> DeleteAsync(long id)
        {
            var ficha = await _fichaRepository.GetByIdAsync(id);
            if (ficha == null)
                throw new NotFoundException("Ficha de producto");

            await _fichaRepository.DeleteAsync(id);
            return new ApiResult(200, "Ficha eliminada");
        }

        public async Task<ApiResult<ProductoFichaDto>> AddLoteAsync(long productoFichaId, AddProductoFichaLoteModel request)
        {
            if (request.Cantidad < 1)
                throw new BusinessRuleViolationException("La cantidad debe ser al menos 1.");

            var numeroLote = request.NumeroLote.Trim();
            if (string.IsNullOrWhiteSpace(numeroLote))
                throw new BusinessRuleViolationException("El número de lote es obligatorio.");

            var existente = await _fichaRepository.GetByIdAsync(productoFichaId);
            if (existente == null)
                throw new NotFoundException("Ficha de producto");

            if (existente.Lotes.Any(l => l.NumeroLote.Equals(numeroLote, StringComparison.OrdinalIgnoreCase)))
                throw new BusinessRuleViolationException("Ya existe un lote con ese número en esta ficha.");

            var lote = new ProductoFichaLoteEntity
            {
                ProductoFichaId = productoFichaId,
                NumeroLote = numeroLote,
                CantidadInicial = request.Cantidad,
                CantidadActual = request.Cantidad,
                FechaVencimiento = request.FechaVencimiento,
                CostoUnitario = request.CostoUnitario,
                Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim()
            };

            var actualizada = await _fichaRepository.AddLoteAsync(lote);
            if (actualizada == null)
                throw new NotFoundException("Ficha de producto");

            return new ApiResult<ProductoFichaDto>(200, MapToDto(actualizada), "Lote agregado");
        }

        public async Task<ApiResult<List<ProductoFichaDto>>> GetBajoStockAsync(int umbralCantidadMaxima)
        {
            if (umbralCantidadMaxima < 0)
                umbralCantidadMaxima = 0;

            var items = await _fichaRepository.GetBajoStockAsync(umbralCantidadMaxima);
            var dtos = items.Select(MapToDto).ToList();
            return new ApiResult<List<ProductoFichaDto>>(200, dtos, "Fichas bajo stock");
        }

        public async Task<ApiResult<List<ProductoFichaDto>>> GetFichasParaSolicitudManualAsync(int umbralCantidadMaxima)
        {
            if (umbralCantidadMaxima < 0)
                umbralCantidadMaxima = 0;

            var items = await _fichaRepository.GetFichasParaSolicitudManualAsync(umbralCantidadMaxima);
            var dtos = items.Select(MapToDto).ToList();
            return new ApiResult<List<ProductoFichaDto>>(200, dtos, "Fichas para solicitud manual");
        }

        public async Task<ApiResult<PagedResult<FichaAbastecimientoIngresoHistoricoDto>>> GetHistoricoIngresosAbastecimientoPagedAsync(long fichaId, int page, int pageSize)
        {
            var ficha = await _fichaRepository.GetByIdAsync(fichaId);
            if (ficha == null)
                throw new NotFoundException("Ficha de producto");

            var pageResult = await _fichaRepository.GetAbastecimientoTrackingsByFichaPagedAsync(fichaId, page, pageSize);
            var dtos = pageResult.Items.Select(t => new FichaAbastecimientoIngresoHistoricoDto
            {
                Id = t.Id,
                FechaOperacion = t.FechaOperacion,
                UsuarioNombre = t.UsuarioNombre,
                Cantidad = t.Cantidad,
                CantidadAnterior = t.CantidadAnterior,
                CantidadNueva = t.CantidadNueva,
                NumeroLote = t.ProductoFichaLote?.NumeroLote,
                Notas = t.Notas
            }).ToList();

            var result = new PagedResult<FichaAbastecimientoIngresoHistoricoDto>
            {
                Items = dtos,
                Total = pageResult.Total,
                Page = pageResult.Page,
                PageSize = pageResult.PageSize
            };

            return new ApiResult<PagedResult<FichaAbastecimientoIngresoHistoricoDto>>(200, result, "Histórico de ingresos por abastecimiento");
        }

        private static ProductoFichaDto MapToDto(ProductoFichaEntity ficha)
        {
            return new ProductoFichaDto
            {
                Id = ficha.Id,
                Codigo = ficha.Codigo,
                ProductoId = ficha.ProductoId,
                ProductoNombre = ficha.Producto?.Nombre ?? "",
                ProveedorId = ficha.ProveedorId,
                ProveedorRazonSocial = ficha.Proveedor?.RazonSocial ?? "",
                CostoUnitario = ficha.CostoUnitario,
                CantidadTotal = ficha.CantidadTotal,
                Observaciones = ficha.Observaciones,
                FechaHoraCreacion = ficha.FechaHoraCreacion,
                Lotes = ficha.Lotes.Select(l => new ProductoFichaLoteDto
                {
                    Id = l.Id,
                    NumeroLote = l.NumeroLote,
                    CantidadActual = l.CantidadActual,
                    CantidadInicial = l.CantidadInicial,
                    FechaVencimiento = l.FechaVencimiento,
                    CostoUnitario = l.CostoUnitario,
                    Observaciones = l.Observaciones,
                    FechaHoraCreacion = l.FechaHoraCreacion
                }).ToList()
            };
        }
    }
}
