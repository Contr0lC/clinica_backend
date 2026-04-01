using Infrastructure.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Role", Schema = "SEG")]
    public class RoleEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(255)]
        public string? Nombre { get; set; }

        public virtual ICollection<UserEntity> Usuarios { get; set; } = new List<UserEntity>();
        public virtual ICollection<RolePermissionEntity> PermisosRol { get; set; } = new List<RolePermissionEntity>();
    }
}
