namespace Application.ModuleCatalogo.Models
{
    public class ProductoDto
    {
        public long Id { get; set; }
        public long CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
    }

    public class CreateProductoModel
    {
        public long CategoriaId { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
    }

    public class UpdateProductoModel : CreateProductoModel
    {
        public long Id { get; set; }
    }
}
