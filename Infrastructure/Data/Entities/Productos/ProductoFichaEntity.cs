using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Infrastructure.Data.Entities.Proveedor;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("ProductoFicha", Schema = "PROD")]
    [Index(nameof(ProductoId))]
    public class ProductoFichaEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(100)]
        public string? Codigo { get; set; }

        [Required]
        public long ProductoId { get; set; }

        [Required]
        public long ProveedorId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal CostoUnitario { get; set; }

        [Required]
        public int Cantidad { get; set; }
        
        [StringLength(100)]
        public string? NumeroLote { get; set; }

        [Required]
        public DateTime? FechaVencimiento { get; set; }

        [Column(TypeName = "text")]
        public string? Observaciones { get; set; }

        public virtual ProductoEntity Producto { get; set; } = null!;
        public virtual ProveedorEntity Proveedor { get; set; } = null!;
    }
}
