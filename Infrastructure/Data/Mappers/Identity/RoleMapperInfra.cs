using Domain.ModuleIdentity.Roles.Enums;
using Domain.ModuleIdentity.Roles.Models;
using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Mappers.Identity
{
    public class RoleMapperInfra
    {
        public Role ToDomainRole(RoleEntity entity)
        {
            var permissions = entity.RolePermissions?
                .Where(rp => rp.Permission != null)
                .Select(rp => Permission.Create(
                    rp.Permission!.Id,
                    rp.Permission.Code!.ToPermissionEnum(),
                    rp.Permission.Description!))
                .ToList() ?? [];

            return Role.Create(entity.Id, entity.Name!, permissions);
        }

        public RoleEntity ToEntityRole(Role domain)
        {
            return new RoleEntity
            {
                Id = domain.Id,
                Name = domain.Name
            };
        }

        public ModulePermissions ToDomainModule(ModulePermissionsEntity entity)
        {
            var permissions = entity.Permissions?
                .OrderBy(p => p.DisplayOrder ?? int.MaxValue)
                .Select(p => Permission.Create(
                    p.Id,
                    p.Code!.ToPermissionEnum(),
                    p.Description!,
                    p.DisplayOrder
                ))
                .ToList() ?? new List<Permission>();

            return ModulePermissions.Create(
                entity.Id,
                entity.Module!,
                entity.Description!,
                permissions
            );
        }

        public ModulePermissionsEntity ToEntityModule(ModulePermissions domain)
        {
            return new ModulePermissionsEntity
            {
                Id = domain.Id,
                Module = domain.Module,
                Description = domain.Description,
            };
        }

    }
}
