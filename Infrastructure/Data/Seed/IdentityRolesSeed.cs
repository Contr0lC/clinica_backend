using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Seed
{
    public static class IdentityRolesSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            var roles = new List<RoleEntity>();

            foreach (var name in IdentitySeed.GetRoleNames())
            {
                if (!await context.Roles.AnyAsync(r => r.Nombre == name))
                {
                    var roleEntity = new RoleEntity { Nombre = name };
                    userAccess.SetAudit(roleEntity, AuditOperation.Add);
                    roles.Add(roleEntity);
                }
            }

            if (roles.Any())
            {
                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }
        }
    }
}
