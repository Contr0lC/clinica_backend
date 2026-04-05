using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Infrastructure.Data.Entities.Catalogo;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("ProductoFicha", Schema = "PROD")]
    [Index(nameof(ProductoId))]
    [Index(nameof(ProveedorId))]
    [Index(nameof(Codigo), IsUnique = true)]
    public class ProductoFichaEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; } = null!;

        [Required]
        public long ProductoId { get; set; }

        [Required]
        public long ProveedorId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal CostoUnitario { get; set; }

        [Required]
        public int CantidadTotal { get; set; }

        [Column(TypeName = "text")]
        public string? Observaciones { get; set; }

        public virtual ProductoEntity Producto { get; set; } = null!;
        public virtual ProveedorEntity Proveedor { get; set; } = null!;
        public virtual ICollection<ProductoFichaLoteEntity> Lotes { get; set; } = new List<ProductoFichaLoteEntity>();
        public virtual ICollection<ProductoFichaTrackingEntity> Trackings { get; set; } = new List<ProductoFichaTrackingEntity>();
    }
}
