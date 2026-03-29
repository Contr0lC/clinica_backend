using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Roles.Enums;

namespace Domain.ModuleIdentity.Roles.Models
{
    public class Permission
    {
        public Guid Id { get; private set; }
        public PermissionEnum Code { get; private set; }
        public string Description { get; private set; }
        public int? DisplayOrder { get; private set; }

        private Permission(Guid id, PermissionEnum code, string description, int? displayOrder)
        {
            if (id == Guid.Empty)
                throw new EmptyFieldException("id");

            Id = id;
            Code = code;
            Description = description;
            DisplayOrder = displayOrder;
        }

        public static Permission Create(Guid? id, PermissionEnum code, string description, int? displayOrder = null)
        {
            return new Permission(
                id ?? Guid.NewGuid(),
                code,
                description,
                displayOrder
            );
        }
    }
}
