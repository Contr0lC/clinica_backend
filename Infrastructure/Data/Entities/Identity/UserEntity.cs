using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("User", Schema = "SEG")]
    [Index(nameof(Identificacion))]
    [Index(nameof(CorreoElectronico), IsUnique = false)]
    [Index(nameof(NombreUsuario), IsUnique = true)]
    public class UserEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? NombreUsuario { get; set; }

        [Required]
        [StringLength(15)]
        public string? Identificacion { get; set; }

        [Required]
        [StringLength(500)]
        public string? Nombres { get; set; }

        [StringLength(500)]
        public string? Apellidos { get; set; }

        [Required]
        [StringLength(255)]
        public string? CorreoElectronico { get; set; }

        [StringLength(500)]
        public string? Telefono { get; set; }

        [StringLength(1000)]
        public string? HashContrasena { get; set; }

        public virtual ICollection<RoleEntity> Roles { get; set; } = new List<RoleEntity>();
    }
}
