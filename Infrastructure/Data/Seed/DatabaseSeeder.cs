using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Domain.ModuleIdentity.Roles.Seed;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;
using Domain.ModuleIdentity.Users.Repositories;

namespace Infrastructure.Data.Seed
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;
        private readonly IUserRepository _userRepository;

        public DatabaseSeeder(ApplicationDbContext context, IUserAccessOperations userAccess, IUserRepository userRepository)
        {
            _context = context;
            _userAccess = userAccess;
            _userRepository = userRepository;
        }

        public async Task SeedAsync()
        {
            await SeedRolesAsync();
            await SeedIdentityDataAsync();
            await SeedRolePermissionsAsync();
            await SeedDefaultUserAsync();
        }

        private async Task SeedRolesAsync()
        {
            var roles = new List<RoleEntity>();

            foreach (var role in IdentitySeed.GetRoles())
            {
                if (!await _context.Roles.AnyAsync(r => r.Name == role.Name))
                {
                    var roleEntity = new RoleEntity { Id = role.Id, Name = role.Name };
                    _userAccess.SetAudit(roleEntity, AuditOperation.Add);
                    roles.Add(roleEntity);
                }
            }

            if (roles.Any())
            {
                await _context.Roles.AddRangeAsync(roles);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedIdentityDataAsync()
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var modules = new List<ModulePermissionsEntity>();

                foreach (var module in IdentitySeed.AllModules)
                {
                    if (!await _context.ModulePermissions.AsNoTracking().AnyAsync(m => m.Module == module.Module))
                    {
                        var moduleEntity = new ModulePermissionsEntity
                        {
                            Id = module.Id,
                            Module = module.Module,
                            Description = module.Description
                        };
                        _userAccess.SetAudit(moduleEntity, AuditOperation.Add);
                        modules.Add(moduleEntity);
                    }
                }

                if (modules.Any())
                {
                    await _context.ModulePermissions.AddRangeAsync(modules);
                    await _context.SaveChangesAsync();
                }

                _context.ChangeTracker.Clear();

                var dbModules = await _context.ModulePermissions
                    .AsNoTracking()
                    .ToListAsync();

                var modulesDictionary = dbModules.ToDictionary(m => m.Module, m => m.Id);

                var permissions = new List<PermissionEntity>();
                var addedPermissionIds = new HashSet<Guid>();

                foreach (var module in IdentitySeed.AllModules)
                {
                    if (!modulesDictionary.ContainsKey(module.Module))
                        continue;

                    var moduleIdFromDb = modulesDictionary[module.Module];

                    foreach (var permission in module.Permissions)
                    {
                        if (!await _context.Permissions.AnyAsync(p => p.Code == permission.Code.ToString() && p.ModulePermissionsId == moduleIdFromDb))
                        {
                            var permEntity = new PermissionEntity
                            {
                                Id = permission.Id,
                                Code = permission.Code.ToString(),
                                Description = permission.Description,
                                ModulePermissionsId = moduleIdFromDb,
                                DisplayOrder = permission.DisplayOrder
                            };
                            _userAccess.SetAudit(permEntity, AuditOperation.Add);
                            permissions.Add(permEntity);
                        }
                    }
                }

                if (permissions.Any())
                {
                    await _context.Permissions.AddRangeAsync(permissions);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task SeedRolePermissionsAsync()
        {
            var adminRole = await _context.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Id == IdentitySeed.Admin.Id);

            if (adminRole == null) return;

            var permissionCodesFromDomain = IdentitySeed.AllModules
                .SelectMany(m => m.Permissions)
                .Select(p => p.Code.ToString())
                .ToHashSet();

            var permissionsFromDb = await _context.Permissions
                .Where(p => permissionCodesFromDomain.Contains(p.Code))
                .Select(p => new { p.Id, p.Code })
                .ToListAsync();

            var permissionIdsFromDb = permissionsFromDb.Select(p => p.Id).ToHashSet();
            var existingRolePermissionIds = adminRole.RolePermissions.Select(rp => rp.PermissionId).ToHashSet();
            var addedAny = false;

            foreach (var permissionId in permissionIdsFromDb)
            {
                if (!existingRolePermissionIds.Contains(permissionId))
                {
                    adminRole.RolePermissions.Add(new RolePermissionEntity
                    {
                        RoleId = adminRole.Id,
                        PermissionId = permissionId
                    });
                    addedAny = true;
                }
            }

            if (addedAny)
            {
                _userAccess.SetAudit(adminRole, AuditOperation.Update);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedDefaultUserAsync()
        {
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "ADMIN");
            if (adminRole == null) return;

            var existingUser = await _userRepository.GetByEmailAsync("test@plantilla.com");
            var existingIdentification = await _userRepository.GetByIdentificationAsync("0950682401");

            if (existingUser != null || existingIdentification != null) return;

            var user = Domain.ModuleIdentity.Users.Models.User.Create(
                id: Guid.NewGuid(),
                identification: "0950682401",
                firstName: "Test",
                lastName: null,
                email: "test@plantilla.com",
                phone: null,
                password: "Root@12345"
            );

            user.AssignRole(adminRole.Id);

            await _userRepository.AddAsync(user);
        }
    }
}
