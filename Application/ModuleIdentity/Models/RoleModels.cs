namespace Application.ModuleIdentity.Models
{
    public class CreateRoleModel
    {
        public string? Name { get; set; }
    }

    public class UpdateRoleModel
    {
        public long Id { get; set; }
        public string? Name { get; set; }
    }

    public class AssignPermissionsToRoleModel
    {
        public long RoleId { get; set; }
        public List<long> PermissionIds { get; set; } = [];
    }

    public class ModulePermissionsDto
    {
        public long Id { get; set; }
        public string Module { get; set; } = "";
        public string Description { get; set; } = "";
        public List<PermissionDto> Permissions { get; set; } = [];
    }

    public class PermissionDto
    {
        public long Id { get; set; }
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
