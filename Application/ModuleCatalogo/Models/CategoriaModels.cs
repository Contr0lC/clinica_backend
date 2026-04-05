namespace Application.ModuleCatalogo.Models
{
    public class CategoriaDto
    {
        public long Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Codigo { get; set; } = "";
        public string? Descripcion { get; set; }
    }

    public class CreateCategoriaModel
    {
        public string? Nombre { get; set; }
        public string? Codigo { get; set; }
        public string? Descripcion { get; set; }
    }

    public class UpdateCategoriaModel : CreateCategoriaModel
    {
        public long Id { get; set; }
    }
}
