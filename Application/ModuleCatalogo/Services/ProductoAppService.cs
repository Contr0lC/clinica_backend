using Application.Common.Models;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleCatalogo.Models;
using Infrastructure.Data.Interfaces.Catalogo;
using Infrastructure.Data.Entities.Catalogo;

namespace Application.ModuleCatalogo.Services
{
    public class ProductoAppService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public ProductoAppService(IProductoRepository productoRepository, ICategoriaRepository categoriaRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<ApiResult> CreateAsync(CreateProductoModel request)
        {
            if (await _categoriaRepository.GetByIdAsync(request.CategoriaId) == null)
                throw new NotFoundException("Categoria");

            var nombre = request.Nombre?.Trim() ?? "";
            if (await _productoRepository.ExistsNombreEnCategoriaAsync(nombre, request.CategoriaId))
                throw new UniqueConstraintViolationException("nombre de producto en este categoria");

            var entity = new ProductoEntity
            {
                CategoriaId = request.CategoriaId,
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim()
            };
            await _productoRepository.AddAsync(entity);
            return new ApiResult(201, "Producto creado correctamente.");
        }

        public async Task<ApiResult<PagedResult<ProductoDto>>> GetPagedAsync(PagedRequest<TextSearchFilter> request)
        {
            var repoRequest = new PagedRequest<string>
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Filter = request.Filter?.Search?.Trim()
            };
            var page = await _productoRepository.GetPagedAsync(repoRequest);
            var result = new PagedResult<ProductoDto>
            {
                Items = page.Items.Select(MapToDto).ToList(),
                Total = page.Total,
                Page = page.Page,
                PageSize = page.PageSize
            };
            return new ApiResult<PagedResult<ProductoDto>>(200, result, "Lista de productos");
        }

        public async Task<ApiResult<List<ProductoDto>>> GetAllAsync()
        {
            var result = await _productoRepository.GetAllAsync();
            return new ApiResult<List<ProductoDto>>(200, result.Select(MapToDto).ToList(), "Todos los productos");
        }

        public async Task<ApiResult<ProductoDto>> GetByIdAsync(long id)
        {
            var p = await _productoRepository.GetByIdAsync(id);
            if (p == null)
                throw new NotFoundException("Producto");
            return new ApiResult<ProductoDto>(200, MapToDto(p), "Producto encontrado");
        }

        public async Task<ApiResult> UpdateAsync(UpdateProductoModel request)
        {
            var actual = await _productoRepository.GetByIdAsync(request.Id);
            if (actual == null)
                throw new NotFoundException("Producto");
            if (await _categoriaRepository.GetByIdAsync(request.CategoriaId) == null)
                throw new NotFoundException("Categoria");

            var nombre = request.Nombre?.Trim() ?? "";
            var mismoNombreYCategoria = actual.CategoriaId == request.CategoriaId
                && string.Equals(actual.Nombre.Trim(), nombre, StringComparison.OrdinalIgnoreCase);
            if (!mismoNombreYCategoria && await _productoRepository.ExistsNombreEnCategoriaAsync(nombre, request.CategoriaId))
                throw new UniqueConstraintViolationException("nombre de producto en esta categoria");

            var entity = new ProductoEntity
            {
                Id = request.Id,
                CategoriaId = request.CategoriaId,
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim()
            };
            if (await _productoRepository.UpdateAsync(entity) == null)
                throw new NotFoundException("Producto");
            return new ApiResult(200, "Producto actualizado correctamente.");
        }

        public async Task<ApiResult> DeleteAsync(long id)
        {
            await _productoRepository.DeleteAsync(id);
            return new ApiResult(200, "Producto eliminado correctamente.");
        }

        private static ProductoDto MapToDto(ProductoEntity p)
        {
            return new ProductoDto
            {
                Id = p.Id,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria?.Nombre ?? "",
                Nombre = p.Nombre,
                Descripcion = p.Descripcion
            };
        }
    }
}
