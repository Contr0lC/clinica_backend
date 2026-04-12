using Infrastructure.Common;
using Infrastructure.Data.Enums;
using Infrastructure.Data.Entities.Catalogo;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("Inventario", Schema = "PROD")]
    [Index(nameof(Codigo), IsUnique = true)]
    public class InventarioEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; } = null!;

        [Required]
        public InventarioTipoEnum Tipo { get; set; }

        [Required]
        public InventarioEstadoEnum Estado { get; set; } = InventarioEstadoEnum.GENERADO;

        public long? CategoriaId { get; set; }

        public long? InventarioOrigenId { get; set; }

        [Column(TypeName = "text")]
        public string? Observaciones { get; set; }

        public virtual CategoriaEntity? Categoria { get; set; }
        public virtual InventarioEntity? InventarioOrigen { get; set; }
        public virtual ICollection<InventarioDetalleEntity> Detalles { get; set; } = new List<InventarioDetalleEntity>();
    }
}
