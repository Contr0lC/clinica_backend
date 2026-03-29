using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Common
{
    public abstract class AuditableEntity
    {
        [Required]
        public bool Active { get; set; } = true;
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public string CreateUser { get; set; } = null!;
        public string? CreateIp { get; set; }
        public string? CreateSession { get; set; }

        public DateTime? UpdateDate { get; set; }
        public string? UpdateUser { get; set; }
        public string? UpdateIp { get; set; }
        public string? UpdateSession { get; set; }

        public DateTime? DeleteDate { get; set; }
        public string? DeleteUser { get; set; }
        public string? DeleteIp { get; set; }
        public string? DeleteSession { get; set; }
    }
}
