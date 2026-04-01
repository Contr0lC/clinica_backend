using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Common
{
    public abstract class AuditableEntity
    {
        [Required]
        public bool Activo { get; set; } = true;
        public string UsuarioCreacion { get; set; } = null!;
        public DateTime FechaHoraCreacion { get; set; } = DateTime.Now;
        public string? UsuarioActualizacion { get; set; }
        public DateTime? FechaHoraActualizacion { get; set; }
        public string? UsuarioEliminacion { get; set; }
        public DateTime? FechaHoraEliminacion { get; set; }
    }
}
