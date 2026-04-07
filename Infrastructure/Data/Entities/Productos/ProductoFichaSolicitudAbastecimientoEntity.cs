using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("ProductoFichaSolicitudAbastecimiento", Schema = "PROD")]
    [Index(nameof(ProductoFichaId))]
    public class ProductoFichaSolicitudAbastecimientoEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long ProductoFichaId { get; set; }

        [Required]
        public DateTime FechaEntregaSolicitada { get; set; }

        [Required]
        public int CantidadSolicitada { get; set; }

        [Required]
        [StringLength(255)]
        public string SolicitanteNombre { get; set; } = null!;

        [Required]
        [StringLength(2000)]
        public string ProveedorRazonSocial { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string ProductoNombre { get; set; } = null!;

        [Required]
        [StringLength(30)]
        public string CodigoFicha { get; set; } = null!;

        [Required]
        public int StockAlMomento { get; set; }

        public bool CorreoEnviado { get; set; }

        public virtual ProductoFichaEntity? ProductoFicha { get; set; }
    }
}
