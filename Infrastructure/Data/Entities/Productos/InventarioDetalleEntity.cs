using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("InventarioDetalle", Schema = "PROD")]
    [Index(nameof(InventarioId))]
    [Index(nameof(ProductoFichaId))]
    public class InventarioDetalleEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long InventarioId { get; set; }

        [Required]
        public long ProductoFichaId { get; set; }

        [Required]
        public int StockSistema { get; set; }

        public int? ConteoFisico { get; set; }

        public int Diferencia { get; set; }

        [Column(TypeName = "text")]
        public string? Observaciones { get; set; }

        public virtual InventarioEntity Inventario { get; set; } = null!;
        public virtual ProductoFichaEntity ProductoFicha { get; set; } = null!;
    }
}
