using Domain.Shared.Repositories;
using Domain.ModuleIdentity.Roles.Models;

namespace Domain.ModuleIdentity.Roles.Repositories
{
    public interface IRoleRepository : IRepository<Role> 
    {
        Task<Role?> GetByNameAsync(string name);
        Task<IEnumerable<ModulePermissions>> GetAllWithPermissionsAsync();
        Task<IEnumerable<Permission>> GetUserPermissionsAsync();
        Task AssignPermissionsAsync(Guid roleId, IEnumerable<Guid> permissionIds);
        Task<IEnumerable<Permission>> GetRolePermissionsAsync(Guid roleId);
    }
}
