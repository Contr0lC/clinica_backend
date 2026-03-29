using Infrastructure.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Identity
{
    [Table("Forgot_Passwords", Schema = "SEG")]
    public class ForgotPasswordEntity : AuditableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(1000)]
        public string? Token { get; set; }

        [Required]
        public DateTime ExpirationDate { get; set; }
    }
}
