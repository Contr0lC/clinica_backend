using Domain.ModuleIdentity.Roles.Models;

namespace Domain.ModuleIdentity.Roles.Services
{
    public class RolePermissionService
    {
        public void GrantPermissions(Role role, IEnumerable<Permission> permissions)
        {
            role.GrantPermissions(permissions);
        }
    }
}
