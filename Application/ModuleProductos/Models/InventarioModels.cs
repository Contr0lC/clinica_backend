namespace Application.ModuleProductos.Models
{
    public class InventarioDto
    {
        public long Id { get; set; }
        public string Codigo { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string Estado { get; set; } = "";
        public long? CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = "";
        public long? InventarioOrigenId { get; set; }
        public string? InventarioOrigenCodigo { get; set; }
        public string? Observaciones { get; set; }
        public int TotalDetalles { get; set; }
        public int TotalContados { get; set; }
        public int TotalConDiferencia { get; set; }
        public DateTime FechaHoraCreacion { get; set; }
        public List<InventarioDetalleDto> Detalles { get; set; } = [];
    }

    public class InventarioDetalleDto
    {
        public long Id { get; set; }
        public long InventarioId { get; set; }
        public long ProductoFichaId { get; set; }
        public string CodigoFicha { get; set; } = "";
        public string ProductoNombre { get; set; } = "";
        public string ProveedorRazonSocial { get; set; } = "";
        public int StockSistema { get; set; }
        public int? ConteoFisico { get; set; }
        public int Diferencia { get; set; }
        public string Comparacion { get; set; } = "";
        public string? Observaciones { get; set; }
    }

    public class CreateInventarioModel
    {
        public string Tipo { get; set; } = "";
        public long? CategoriaId { get; set; }
        public long? InventarioOrigenId { get; set; }
        public string? Observaciones { get; set; }
    }

    public class UpdateInventarioDetalleConteoModel
    {
        public long Id { get; set; }
        public int? ConteoFisico { get; set; }
        public string? Observaciones { get; set; }
    }

    public class UpdateInventarioDetallesConteoMasivoModel
    {
        public List<UpdateInventarioDetalleConteoModel> Detalles { get; set; } = [];
    }

    public class InventarioListItemDto
    {
        public long Id { get; set; }
        public string Codigo { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string Estado { get; set; } = "";
        public string CategoriaNombre { get; set; } = "";
        public string? Observaciones { get; set; }
        public DateTime FechaHoraCreacion { get; set; }
    }
}
