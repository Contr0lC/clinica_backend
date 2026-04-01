using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Proveedor
{
    [Table("Proveedor", Schema = "CAT")]
    [Index(nameof(RazonSocial)), Index(nameof(Ruc))]
    public class ProveedorEntity : AuditableEntity
    {
        [Key]
        public long Id { get; set; }

        [StringLength(20)]
        public string? Ruc { get; set; }
        
        [Required]
        [StringLength(2000)]
        public string RazonSocial { get; set; } = null!;

        [StringLength(500)]
        public string? Direccion { get; set; }

        [Required]
        [StringLength(255)]
        public string? CorreoElectronico { get; set; }

        [StringLength(50)]
        public string? Telefono { get; set; }

        [Required]
        [StringLength(300)]
        public string? PersonaResponsable { get; set; }

        [Column(TypeName = "text")]
        public string? Observaciones { get; set; }
    }
}
