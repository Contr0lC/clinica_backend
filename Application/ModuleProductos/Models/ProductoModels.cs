namespace Application.ModuleProductos.Models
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

    public class ProductoFichaDto
    {
        public long Id { get; set; }
        public string? Codigo { get; set; }
        public long ProductoId { get; set; }
        public string ProductoNombre { get; set; } = "";
        public long ProveedorId { get; set; }
        public string ProveedorNombre { get; set; } = "";
        public decimal CostoUnitario { get; set; }
        public int Cantidad { get; set; }
        public string? NumeroLote { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string? Observaciones { get; set; }
    }

    public class CreateProductoFichaModel
    {
        public long ProductoId { get; set; }
        public long ProveedorId { get; set; }
        public decimal CostoUnitario { get; set; }
        public int Cantidad { get; set; }
        public string? NumeroLote { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string? Observaciones { get; set; }
    }
}
