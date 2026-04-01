namespace Application.ModuleProveedor.Models
{
    public class ProveedorDto
    {
        public long Id { get; set; }
        public string RazonSocial { get; set; } = "";
        public string? Direccion { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? Telefono { get; set; }
        public string? PersonaResponsable { get; set; }
        public string? Ruc { get; set; }
        public string? Observaciones { get; set; }
    }

    public class CreateProveedorModel
    {
        public string? RazonSocial { get; set; }
        public string? Direccion { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? Telefono { get; set; }
        public string? PersonaResponsable { get; set; }
        public string? Ruc { get; set; }
        public string? Observaciones { get; set; }
    }

    public class UpdateProveedorModel : CreateProveedorModel
    {
        public long Id { get; set; }
    }
}
