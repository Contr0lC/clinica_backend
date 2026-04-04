using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data.Entities.Catalogo;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Productos
{
    [Table("Producto", Schema = "PROD")]
    [Index(nameof(Nombre), nameof(CategoriaId))]
    public class ProductoEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long CategoriaId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Nombre { get; set; } = null!;

        [Column(TypeName = "text")]
        public string? Descripcion { get; set; }

        public virtual CategoriaEntity Categoria { get; set; } = null!;
        public virtual ICollection<ProductoFichaEntity> Fichas { get; set; } = new List<ProductoFichaEntity>();
    }
}
