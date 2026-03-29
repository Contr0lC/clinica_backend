using Domain.ModuleIdentity.Roles.Enums;
using Domain.ModuleIdentity.Roles.Models;

namespace Domain.ModuleIdentity.Roles.Builder
{
    public class PermissionBuilder
    {
        private Guid? _id;
        private PermissionEnum? _code;
        private string? _description;
        private int? _displayOrder;

        public PermissionBuilder WithId(Guid id) => SetProperty(ref _id, id);
        public PermissionBuilder WithCode(PermissionEnum code) => SetProperty(ref _code, code);
        public PermissionBuilder WithDescription(string description) => SetProperty(ref _description, description);
        public PermissionBuilder WithDisplayOrder(int? displayOrder) => SetProperty(ref _displayOrder, displayOrder);

        public Permission Build()
        {
            return Permission.Create(
                _id,
                _code!.Value,
                _description!,
                _displayOrder
            );
        }

        private PermissionBuilder SetProperty<T>(ref T field, T value)
        {
            field = value;
            return this;
        } 
    }
}
