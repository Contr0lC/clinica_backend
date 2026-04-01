using Infrastructure.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Permission", Schema = "SEG")]
    public class PermissionEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(255)]
        public string? Codigo { get; set; }

        [Required]
        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required]
        public long ModuloPermisosId { get; set; }

        public int? OrdenVisualizacion { get; set; }

        public virtual ModulePermissionsEntity? ModuloPermisos { get; set; }
    }
}
