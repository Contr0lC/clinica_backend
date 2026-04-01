using Application.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleCatalogo.Models;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Interfaces.Catalogo;

namespace Application.ModuleCatalogo.Services
{
    public class CatalogoAppService
    {
        private readonly ITipoRepository _tipoRepository;

        public CatalogoAppService(ITipoRepository tipoRepository)
        {
            _tipoRepository = tipoRepository;
        }

        public async Task<ApiResult> CreateTipoAsync(CreateTipoModel request)
        {
            var nombre = request.Nombre?.Trim() ?? "";
            if (await _tipoRepository.ExistsNombreAsync(nombre, null))
                throw new UniqueConstraintViolationException("nombre de tipo");

            var entity = new TipoEntity
            {
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim()
            };

            await _tipoRepository.AddAsync(entity);
            return new ApiResult(201, "Tipo creado correctamente.");
        }

        public async Task<ApiResult> UpdateTipoAsync(UpdateTipoModel request)
        {
            if (await _tipoRepository.GetByIdAsync(request.Id) == null)
                throw new NotFoundException("Tipo");

            var nombre = request.Nombre?.Trim() ?? "";
            if (await _tipoRepository.ExistsNombreAsync(nombre, request.Id))
                throw new UniqueConstraintViolationException("nombre de tipo");

            var entity = new TipoEntity
            {
                Id = request.Id,
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim()
            };
            if (await _tipoRepository.UpdateAsync(entity) == null)
                throw new NotFoundException("Tipo");
            return new ApiResult(200, "Tipo actualizado correctamente.");
        }

        public async Task<ApiResult> DeleteTipoAsync(long id)
        {
            if (await _tipoRepository.GetByIdAsync(id) == null)
                throw new NotFoundException("Tipo");

            await _tipoRepository.DeleteAsync(id);
            return new ApiResult(200, "Tipo eliminado correctamente.");
        }

        public async Task<ApiResult<TipoDto>> GetTipoByIdAsync(long id)
        {
            var t = await _tipoRepository.GetByIdAsync(id);
            if (t == null)
                throw new NotFoundException("Tipo");

            return new ApiResult<TipoDto>(200, MapTipoDto(t), "Tipo encontrado");
        }

        public async Task<ApiResult<List<TipoDto>>> GetTiposActivosAsync()
        {
            var list = await _tipoRepository.GetAllAsync();
            var dtos = list.Select(MapTipoDto).ToList();
            return new ApiResult<List<TipoDto>>(200, dtos, "Tipos");
        }

        private static TipoDto MapTipoDto(TipoEntity t)
        {
            return new TipoDto { Id = t.Id, Nombre = t.Nombre, Descripcion = t.Descripcion };
        }
    }
}
