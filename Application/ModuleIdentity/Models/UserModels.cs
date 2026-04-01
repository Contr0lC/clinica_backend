namespace Application.ModuleIdentity.Models
{
    public class UserDto
    {
        public long Id { get; set; }
        public string? Username { get; set; }
        public string? Identification { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }

    public class RoleDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class CreateUserModel
    {
        public string? Username { get; set; }
        public string? Identification { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Password { get; set; }
        public long RoleId { get; set; }
    }

    public class UpdateUserModel
    {
        public long Id { get; set; }
        public string? Username { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public long? RoleId { get; set; }
    }

    public class UserListFilter
    {
        public string? Search { get; set; }
    }
}
