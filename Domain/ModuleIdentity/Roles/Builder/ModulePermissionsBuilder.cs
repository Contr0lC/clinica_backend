using Domain.ModuleIdentity.Roles.Models;

namespace Domain.ModuleIdentity.Roles.Builder
{
    public class ModulePermissionsBuilder
    {
        private Guid? _id;
        private string? _module;
        private string? _description;
        private List<Permission> _permissions = [];

        public ModulePermissionsBuilder WithId(Guid id) => SetProperty(ref _id, id);
        public ModulePermissionsBuilder WithModule(string module) => SetProperty(ref _module, module);
        public ModulePermissionsBuilder WithDescription(string description) => SetProperty(ref _description, description);
        public ModulePermissionsBuilder AddPermissions(IEnumerable<Permission> permissions)
        {
            _permissions.AddRange(permissions);
            return this;
        }

        public ModulePermissions Build()
        {
            return ModulePermissions.Create(
                _id,
                _module ?? "",
                _description ?? "",
                _permissions
            );
        }

        private ModulePermissionsBuilder SetProperty<T>(ref T field, T value)
        {
            field = value;
            return this;
        }
    }
}
