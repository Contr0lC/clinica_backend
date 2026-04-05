using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("ProductoFichaLote", Schema = "PROD")]
    [Index(nameof(ProductoFichaId))]
    [Index(nameof(NumeroLote))]
    public class ProductoFichaLoteEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long ProductoFichaId { get; set; }

        [Required]
        [StringLength(100)]
        public string NumeroLote { get; set; } = null!;

        [Required]
        public int CantidadActual { get; set; }

        [Required]
        public int CantidadInicial { get; set; }

        [Required]
        public DateTime FechaVencimiento { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        [Required]
        public decimal CostoUnitario { get; set; }

        [Column(TypeName = "text")]
        public string? Observaciones { get; set; }

        public virtual ProductoFichaEntity ProductoFicha { get; set; } = null!;
        public virtual ICollection<ProductoFichaTrackingEntity> Trackings { get; set; } = new List<ProductoFichaTrackingEntity>();
    }
}
