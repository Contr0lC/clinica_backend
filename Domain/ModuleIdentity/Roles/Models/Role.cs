using Domain.Shared.Utils;
using Domain.Shared.Exceptions;
using System.Text.RegularExpressions;

namespace Domain.ModuleIdentity.Roles.Models
{
    public class Role
    {
        private const string NoNumbersPattern = "\\d";
        private readonly List<Permission> _permissions = new();

        public Guid Id { get; private set; }
        public string Name { get; private set; }

        public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();

        private Role(Guid id, string name)
        {
            Validate(id, name);
            Id = id;
            Name = StringUtils.NormalizeUpper(name);
        }

        public static Role FromId(Guid id)
        {
            if (id == Guid.Empty)
                throw new EmptyFieldException("id");

            return new Role(id, "Undefined");
        }

        public static Role Create(string name)
        {
            return new Role(Guid.NewGuid(), name);
        }

        public static Role Create(Guid? id, string name, IEnumerable<Permission>? permissions = null)
        {
            var role = new Role(id ?? Guid.NewGuid(), name);

            if (permissions != null)
            {
                role.GrantPermissions(permissions);
            }
            return role;
        }

        public void Update(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new EmptyFieldException("nombre");

            if (Regex.IsMatch(newName, NoNumbersPattern))
                throw new BusinessRuleViolationException("El nombre no puede contener números.");

            Name = StringUtils.NormalizeCapitalize(newName);
        }

        public void GrantPermissions(IEnumerable<Permission> permissions)
        {
            foreach (var permission in permissions)
            {
                if (_permissions.Any(p => p.Id == permission.Id))
                    continue;

                _permissions.Add(permission);
            }
        }

        private static void Validate(Guid id, string name)
        {
            if (id == Guid.Empty)
                throw new EmptyFieldException("id");

            if (string.IsNullOrWhiteSpace(name))
                throw new EmptyFieldException("nombre");

            if (Regex.IsMatch(name, NoNumbersPattern))
                throw new BusinessRuleViolationException("El nombre no puede contener números.");
        }
    }
}
