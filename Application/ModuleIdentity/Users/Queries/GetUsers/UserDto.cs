using Application.ModuleIdentity.Roles.Queries.GetRoles;

namespace Application.ModuleIdentity.Users.Queries.GetUsers
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string? Identification { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public RoleDto[] Roles { get; set; } = Array.Empty<RoleDto>();
    }
}
