using Application.Common.Models;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleCatalogo.Models;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Interfaces.Catalogo;

namespace Application.ModuleCatalogo.Services
{
    public class ProveedorAppService
    {
        private readonly IProveedorRepository _proveedorRepository;

        public ProveedorAppService(IProveedorRepository proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }

        public async Task<ApiResult> CreateAsync(CreateProveedorModel request)
        {
            var entity = MapToEntity(request);
            await _proveedorRepository.AddAsync(entity);
            return new ApiResult(201, "Proveedor creado correctamente.");
        }

        public async Task<ApiResult<PagedResult<ProveedorDto>>> GetPagedAsync(PagedRequest<TextSearchFilter> request)
        {
            var repoRequest = new PagedRequest<string>
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Filter = request.Filter?.Search?.Trim()
            };
            var page = await _proveedorRepository.GetPagedAsync(repoRequest);
            var result = new PagedResult<ProveedorDto>
            {
                Items = page.Items.Select(MapToDto).ToList(),
                Total = page.Total,
                Page = page.Page,
                PageSize = page.PageSize
            };
            return new ApiResult<PagedResult<ProveedorDto>>(200, result, "Lista de proveedores");
        }

        public async Task<ApiResult<List<ProveedorDto>>> GetAllAsync()
        {
            var list = await _proveedorRepository.GetAllAsync();
            var dtos = list.Select(MapToDto).ToList();
            return new ApiResult<List<ProveedorDto>>(200, dtos, "Proveedores");
        }

        public async Task<ApiResult<ProveedorDto>> GetByIdAsync(long id)
        {
            var p = await _proveedorRepository.GetByIdAsync(id);
            if (p == null)
                throw new NotFoundException("Proveedor");
            return new ApiResult<ProveedorDto>(200, MapToDto(p), "Proveedor encontrado");
        }

        public async Task<ApiResult> UpdateAsync(UpdateProveedorModel request)
        {
            var existing = await _proveedorRepository.GetByIdAsync(request.Id);
            if (existing == null)
                throw new NotFoundException("Proveedor");

            var entity = MapToEntity(request);
            entity.Id = request.Id;
            var updated = await _proveedorRepository.UpdateAsync(entity);
            if (updated == null)
                throw new NotFoundException("Proveedor");
            return new ApiResult(200, "Proveedor actualizado correctamente.");
        }

        public async Task<ApiResult> DeleteAsync(long id)
        {
            await _proveedorRepository.DeleteAsync(id);
            return new ApiResult(200, "Proveedor eliminado correctamente.");
        }

        private static ProveedorEntity MapToEntity(CreateProveedorModel m)
        {
            return new ProveedorEntity
            {
                RazonSocial = m.RazonSocial?.Trim() ?? "",
                Direccion = string.IsNullOrWhiteSpace(m.Direccion) ? null : m.Direccion.Trim(),
                CorreoElectronico = string.IsNullOrWhiteSpace(m.CorreoElectronico) ? null : m.CorreoElectronico.Trim(),
                Telefono = string.IsNullOrWhiteSpace(m.Telefono) ? null : m.Telefono.Trim(),
                PersonaResponsable = string.IsNullOrWhiteSpace(m.PersonaResponsable) ? null : m.PersonaResponsable.Trim(),
                Ruc = string.IsNullOrWhiteSpace(m.Ruc) ? null : m.Ruc.Trim(),
                Observaciones = string.IsNullOrWhiteSpace(m.Observaciones) ? null : m.Observaciones.Trim()
            };
        }

        private static ProveedorDto MapToDto(ProveedorEntity p)
        {
            return new ProveedorDto
            {
                Id = p.Id,
                RazonSocial = p.RazonSocial,
                Direccion = p.Direccion,
                CorreoElectronico = p.CorreoElectronico,
                Telefono = p.Telefono,
                PersonaResponsable = p.PersonaResponsable,
                Ruc = p.Ruc,
                Observaciones = p.Observaciones
            };
        }
    }
}
