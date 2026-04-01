using Application.Common;
using Application.Common.Responses;
using Infrastructure.Common.Exceptions;
using Application.ModuleIdentity.Models;
using Infrastructure.Data.Entities.Identity;
using Infrastructure.Data.Interfaces.Identity;

namespace Application.ModuleIdentity.Services
{
    public class RoleAppService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleAppService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ApiResult> CreateAsync(CreateRoleModel request)
        {
            var name = StringUtils.NormalizeUpper(request.Name?.Trim() ?? "");

            if (await _roleRepository.GetByNameAsync(name) != null)
                throw new UniqueConstraintViolationException("nombre");

            var entity = new RoleEntity
            {
                Nombre = name
            };

            await _roleRepository.AddAsync(entity);
            return new ApiResult(201, "Rol creado exitosamente.");
        }

        public async Task<ApiResult<List<RoleDto>>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();
            var dtos = roles.Select(r => new RoleDto { Id = r.Id, Name = r.Nombre ?? "" }).ToList();
            return new ApiResult<List<RoleDto>>(200, dtos, "Lista de roles");
        }

        public async Task<ApiResult<List<ModulePermissionsDto>>> GetModulesWithPermissionsAsync()
        {
            var modules = await _roleRepository.GetAllWithPermissionsAsync();
            var dtos = modules.Select(m => new ModulePermissionsDto
            {
                Id = m.Id,
                Module = m.Modulo ?? "",
                Description = m.Descripcion ?? "",
                Permissions = m.Permisos
                    .OrderBy(p => p.OrdenVisualizacion ?? int.MaxValue)
                    .Select(p => new PermissionDto
                    {
                        Id = p.Id,
                        Code = p.Codigo ?? "",
                        Description = p.Descripcion ?? ""
                    })
                    .ToList()
            }).ToList();

            return new ApiResult<List<ModulePermissionsDto>>(200, dtos, "Módulos y permisos");
        }

        public async Task<ApiResult<List<PermissionDto>>> GetUserPermissionsAsync()
        {
            var permissions = await _roleRepository.GetUserPermissionsAsync();
            var dtos = MapPermissions(permissions);
            return new ApiResult<List<PermissionDto>>(200, dtos, "Permisos del usuario");
        }

        public async Task<ApiResult<List<PermissionDto>>> GetRolePermissionsAsync(long roleId)
        {
            var permissions = await _roleRepository.GetRolePermissionsAsync(roleId);
            var dtos = MapPermissions(permissions);
            return new ApiResult<List<PermissionDto>>(200, dtos, "Permisos del rol");
        }

        public async Task<ApiResult> AssignPermissionsAsync(AssignPermissionsToRoleModel request)
        {
            await _roleRepository.AssignPermissionsAsync(request.RoleId, request.PermissionIds);
            return new ApiResult(200, "Permisos asignados correctamente.");
        }

        public async Task<ApiResult> UpdateAsync(UpdateRoleModel request)
        {
            var role = await _roleRepository.GetByIdAsync(request.Id);
            if (role == null)
                throw new NotFoundException("Rol");

            var name = StringUtils.NormalizeUpper(request.Name?.Trim() ?? "");

            var existingRole = await _roleRepository.GetByNameAsync(name);
            if (existingRole != null && existingRole.Id != request.Id)
                throw new UniqueConstraintViolationException("nombre");

            await _roleRepository.UpdateAsync(new RoleEntity { Id = request.Id, Nombre = name });
            return new ApiResult(200, "Rol actualizado exitosamente.");
        }

        public async Task<ApiResult> DeleteAsync(long id)
        {
            await _roleRepository.DeleteAsync(id);
            return new ApiResult(200, "Rol eliminado exitosamente.");
        }

        private static List<PermissionDto> MapPermissions(IEnumerable<PermissionEntity> permissions)
        {
            return permissions
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    Code = p.Codigo ?? "",
                    Description = p.Descripcion ?? ""
                })
                .ToList();
        }
    }
}
