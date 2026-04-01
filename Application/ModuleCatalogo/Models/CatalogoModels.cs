namespace Application.ModuleCatalogo.Models
{
    public class TipoDto
    {
        public long Id { get; set; }
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
    }

    public class CreateTipoModel
    {
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
    }

    public class UpdateTipoModel : CreateTipoModel
    {
        public long Id { get; set; }
    }
}
