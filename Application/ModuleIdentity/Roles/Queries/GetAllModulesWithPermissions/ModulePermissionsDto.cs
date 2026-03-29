namespace Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions
{
    public class ModulePermissionsDto
    {
        public Guid Id { get; set; }
        public string Module { get; set; }
        public string Description { get; set; }
        public List<PermissionDto> Permissions { get; set; } = [];
    }
}
