using Application.Common.Models;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleProductos.Models;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Interfaces.Productos;
using Infrastructure.Data.Interfaces.Proveedor;

namespace Application.ModuleProductos.Services
{
    public class ProductoFichaAppService
    {
        private readonly IProductoFichaRepository _fichaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IProveedorRepository _proveedorRepository;

        public ProductoFichaAppService(
            IProductoFichaRepository fichaRepository,
            IProductoRepository productoRepository,
            IProveedorRepository proveedorRepository)
        {
            _fichaRepository = fichaRepository;
            _productoRepository = productoRepository;
            _proveedorRepository = proveedorRepository;
        }

        public async Task<ApiResult> CreateAsync(CreateProductoFichaModel request)
        {
            if (await _productoRepository.GetByIdAsync(request.ProductoId) == null)
                throw new NotFoundException("Producto");
            if (await _proveedorRepository.GetByIdAsync(request.ProveedorId) == null)
                throw new NotFoundException("Proveedor");

            var entity = new ProductoFichaEntity
            {
                ProductoId = request.ProductoId,
                ProveedorId = request.ProveedorId,
                CostoUnitario = request.CostoUnitario,
                Cantidad = request.Cantidad,
                NumeroLote = string.IsNullOrWhiteSpace(request.NumeroLote) ? null : request.NumeroLote.Trim(),
                FechaVencimiento = request.FechaVencimiento,
                Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim()
            };
            await _fichaRepository.AddAsync(entity);
            return new ApiResult(201, "Ficha de producto registrada correctamente.");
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
            return new ApiResult<PagedResult<ProductoFichaDto>>(200, result, "Lista de fichas de producto");
        }

        private static ProductoFichaDto MapToDto(ProductoFichaEntity f)
        {
            return new ProductoFichaDto
            {
                Id = f.Id,
                Codigo = f.Codigo,
                ProductoId = f.ProductoId,
                ProductoNombre = f.Producto?.Nombre ?? "",
                ProveedorId = f.ProveedorId,
                ProveedorNombre = f.Proveedor?.RazonSocial ?? "",
                CostoUnitario = f.CostoUnitario,
                Cantidad = f.Cantidad,
                NumeroLote = f.NumeroLote,
                FechaVencimiento = f.FechaVencimiento,
                Observaciones = f.Observaciones
            };
        }
    }
}
