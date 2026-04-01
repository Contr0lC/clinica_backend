using Infrastructure.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Module_Permissions", Schema = "SEG")]
    public class ModulePermissionsEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(255)]
        public string? Modulo { get; set; }

        [Required]
        [StringLength(500)]
        public string? Descripcion { get; set; }

        public virtual ICollection<PermissionEntity> Permisos { get; set; } = new List<PermissionEntity>();
    }
}
