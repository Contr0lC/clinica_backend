using Domain.Shared.Exceptions;

namespace Domain.ModuleIdentity.Roles.Models
{
    public class ModulePermissions
    {
        private readonly List<Permission> _permissions = new();

        public Guid Id { get; private set; }
        public string Module { get; private set; }
        public string Description { get; private set; }

        public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();

        private ModulePermissions(
            Guid id,
            string module,
            string description,
            IEnumerable<Permission>? permissions = null)
        {
            if (id == Guid.Empty)
                throw new EmptyFieldException("id");

            if (string.IsNullOrWhiteSpace(module))
                throw new EmptyFieldException("module");

            if (string.IsNullOrWhiteSpace(description))
                throw new EmptyFieldException("description");

            Id = id;
            Module = module;
            Description = description;

            if (permissions != null)
            {
                foreach (var permission in permissions)
                {
                    _permissions.Add(permission);
                }
            }
        }

        public static ModulePermissions Create(
            Guid? id,
            string module,
            string description,
            IEnumerable<Permission>? permissions = null)
        {
            return new ModulePermissions(
                id ?? Guid.NewGuid(),
                module,
                description,
                permissions
            );
        }
    }
}
