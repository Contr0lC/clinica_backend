using Infrastructure.Common;
using Infrastructure.Data.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("ProductoFichaTracking", Schema = "PROD")]
    [Index(nameof(ProductoFichaId))]
    [Index(nameof(ProductoFichaLoteId))]
    [Index(nameof(FechaOperacion))]
    public class ProductoFichaTrackingEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long ProductoFichaId { get; set; }

        public long? ProductoFichaLoteId { get; set; }

        [Required]
        public ProductoFichaTrackingOperationEnum Operacion { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        public int CantidadAnterior { get; set; }

        [Required]
        public int CantidadNueva { get; set; }

        [Required]
        public DateTime FechaOperacion { get; set; }

        [Required]
        public long UsuarioId { get; set; }

        [Required]
        [StringLength(255)]
        public string UsuarioNombre { get; set; } = null!;

        [Column(TypeName = "text")]
        public string? Notas { get; set; }

        public virtual ProductoFichaEntity ProductoFicha { get; set; } = null!;
        public virtual ProductoFichaLoteEntity? ProductoFichaLote { get; set; }
    }
}
