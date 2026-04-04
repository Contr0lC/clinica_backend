using Application.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleCatalogo.Models;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Interfaces.Catalogo;

namespace Application.ModuleCatalogo.Services
{
    public class CategoriaAppService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaAppService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> CreateCategoriaAsync(CreateCategoriaModel request)
        {
            var nombre = request.Nombre?.Trim() ?? "";
            if (await _repository.ExistsNombreAsync(nombre, null))
                throw new UniqueConstraintViolationException("nombre");

            var entity = new CategoriaEntity
            {
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim()
            };

            await _repository.AddAsync(entity);
            return new ApiResult(201, "Categoria creado correctamente.");
        }

        public async Task<ApiResult> UpdateCategoriaAsync(UpdateCategoriaModel request)
        {
            if (await _repository.GetByIdAsync(request.Id) == null)
                throw new NotFoundException("Categoria");

            var nombre = request.Nombre?.Trim() ?? "";
            if (await _repository.ExistsNombreAsync(nombre, request.Id))
                throw new UniqueConstraintViolationException("nombre");

            var entity = new CategoriaEntity
            {
                Id = request.Id,
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim()
            };
            if (await _repository.UpdateAsync(entity) == null)
                throw new NotFoundException("Categoria");
            return new ApiResult(200, "Categoria actualizado correctamente.");
        }

        public async Task<ApiResult> DeleteCategoriaAsync(long id)
        {
            if (await _repository.GetByIdAsync(id) == null)
                throw new NotFoundException("Categoria");

            await _repository.DeleteAsync(id);
            return new ApiResult(200, "Categoria eliminado correctamente.");
        }

        public async Task<ApiResult<CategoriaDto>> GetCategoriaByIdAsync(long id)
        {
            var t = await _repository.GetByIdAsync(id);
            if (t == null)
                throw new NotFoundException("Categoria");

            return new ApiResult<CategoriaDto>(200, MapCategoriaDto(t), "Categoria encontrado");
        }

        public async Task<ApiResult<List<CategoriaDto>>> GetCategoriasActivosAsync()
        {
            var list = await _repository.GetAllAsync();
            var dtos = list.Select(MapCategoriaDto).ToList();
            return new ApiResult<List<CategoriaDto>>(200, dtos, "Categorias");
        }

        private static CategoriaDto MapCategoriaDto(CategoriaEntity t)
        {
            return new CategoriaDto { Id = t.Id, Nombre = t.Nombre, Descripcion = t.Descripcion };
        }
    }
}
