using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Seed
{
    public static class IdentityModulesPermissionsSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var modules = new List<ModulePermissionsEntity>();

                foreach (var module in IdentitySeed.AllModules)
                {
                    if (!await context.ModulePermissions.AsNoTracking().AnyAsync(m => m.Modulo == module.ModuleKey))
                    {
                        var moduleEntity = new ModulePermissionsEntity
                        {
                            Modulo = module.ModuleKey,
                            Descripcion = module.Description
                        };
                        userAccess.SetAudit(moduleEntity, AuditOperation.Add);
                        modules.Add(moduleEntity);
                    }
                }

                if (modules.Any())
                {
                    await context.ModulePermissions.AddRangeAsync(modules);
                    await context.SaveChangesAsync();
                }

                context.ChangeTracker.Clear();

                var dbModules = await context.ModulePermissions
                    .AsNoTracking()
                    .ToListAsync();

                var modulesDictionary = dbModules.ToDictionary(m => m.Modulo!, m => m.Id);

                var permissions = new List<PermissionEntity>();
                foreach (var module in IdentitySeed.AllModules)
                {
                    if (!modulesDictionary.ContainsKey(module.ModuleKey))
                        continue;

                    var moduleIdFromDb = modulesDictionary[module.ModuleKey];

                    foreach (var permission in module.Permissions)
                    {
                        if (!await context.Permissions.AnyAsync(p =>
                                p.Codigo == permission.Code.ToString() && p.ModuloPermisosId == moduleIdFromDb))
                        {
                            var permEntity = new PermissionEntity
                            {
                                Codigo = permission.Code.ToString(),
                                Descripcion = permission.Description,
                                ModuloPermisosId = moduleIdFromDb,
                                OrdenVisualizacion = permission.DisplayOrder
                            };
                            userAccess.SetAudit(permEntity, AuditOperation.Add);
                            permissions.Add(permEntity);
                        }
                    }
                }

                if (permissions.Any())
                {
                    await context.Permissions.AddRangeAsync(permissions);
                    await context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
