using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Seed
{
    public static class IdentityAdminRolePermissionsSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            var adminRole = await context.Roles
                .Include(r => r.PermisosRol)
                .FirstOrDefaultAsync(r => r.Nombre == "ADMIN");

            if (adminRole == null) return;

            var permissionCodesFromSeed = IdentitySeed.AllModules
                .SelectMany(m => m.Permissions)
                .Select(p => p.Code.ToString())
                .ToHashSet();

            var permissionsFromDb = await context.Permissions
                .Where(p => p.Codigo != null && permissionCodesFromSeed.Contains(p.Codigo))
                .Select(p => new { p.Id, p.Codigo })
                .ToListAsync();

            var permissionIdsFromDb = permissionsFromDb.Select(p => p.Id).ToHashSet();
            var existingRolePermissionIds = adminRole.PermisosRol.Select(rp => rp.PermisoId).ToHashSet();
            var addedAny = false;

            foreach (var permissionId in permissionIdsFromDb)
            {
                if (!existingRolePermissionIds.Contains(permissionId))
                {
                    adminRole.PermisosRol.Add(new RolePermissionEntity
                    {
                        RolId = adminRole.Id,
                        PermisoId = permissionId
                    });
                    addedAny = true;
                }
            }

            if (addedAny)
            {
                userAccess.SetAudit(adminRole, AuditOperation.Update);
                await context.SaveChangesAsync();
            }
        }
    }
}
