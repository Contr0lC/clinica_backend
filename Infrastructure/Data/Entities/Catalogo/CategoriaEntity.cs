using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Infrastructure.Data.Entities.Productos;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Data.Entities.Catalogo
{
    [Table("Categoria", Schema = "CAT")]
    [Index(nameof(Nombre))]
    public class CategoriaEntity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; } = null!;

        [Column(TypeName = "text")]
        public string? Descripcion { get; set; }

        public virtual ICollection<ProductoEntity> Productos { get; set; } = new List<ProductoEntity>();
    }
}
