using Infrastructure.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Forgot_Passwords", Schema = "SEG")]
    public class ForgotPasswordEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long UsuarioId { get; set; }

        [Required]
        [StringLength(1000)]
        public string? Token { get; set; }

        [Required]
        public DateTime FechaExpiracion { get; set; }
    }
}
