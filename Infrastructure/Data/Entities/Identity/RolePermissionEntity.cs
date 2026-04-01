using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Role_Permission", Schema = "SEG")]
    public class RolePermissionEntity
    {
        public long RolId { get; set; }

        public long PermisoId { get; set; }

        public virtual RoleEntity Rol { get; set; } = null!;
        public virtual PermissionEntity Permiso { get; set; } = null!;
    }
}
