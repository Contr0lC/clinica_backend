using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Role_Permission", Schema = "SEG")]
    public class RolePermissionEntity
    {
        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }

        public virtual RoleEntity Role { get; set; } = null!;
        public virtual PermissionEntity Permission { get; set; } = null!;
    }
}
