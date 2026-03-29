using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("User", Schema = "SEG")]
    [Index(nameof(Identificacion))]
    [Index(nameof(Email))]
    public class UserEntity : AuditableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(15)]
        public string? Identificacion { get; set; }

        [Required]
        [StringLength(500)]
        public string? FirstName { get; set; }

        [StringLength(500)]
        public string? LastName { get; set; }

        [Required]
        [StringLength(255)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? Phone { get; set; }

        [StringLength(1000)]
        public string? PasswordHash { get; set; }

        public virtual ICollection<RoleEntity> Roles { get; set; } = new List<RoleEntity>();
    }
}
