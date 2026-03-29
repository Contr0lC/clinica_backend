using Infrastructure.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Permission", Schema = "SEG")]
    public class PermissionEntity : AuditableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(255)]
        public string? Code { get; set; }

        [Required]
        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public Guid ModulePermissionsId { get; set; }

        public int? DisplayOrder { get; set; }

        public virtual ModulePermissionsEntity? ModulePermissions { get; set; }
    }
}