using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Interfaces.Identity
{
    public interface IRoleRepository : IRepository<RoleEntity>
    {
        Task<RoleEntity?> GetByNameAsync(string name);
        Task<IEnumerable<ModulePermissionsEntity>> GetAllWithPermissionsAsync();
        Task<IEnumerable<PermissionEntity>> GetUserPermissionsAsync();
        Task AssignPermissionsAsync(long roleId, IEnumerable<long> permissionIds);
        Task<IEnumerable<PermissionEntity>> GetRolePermissionsAsync(long roleId);
    }
}
