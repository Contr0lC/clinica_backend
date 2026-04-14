namespace Application.ModuleProductos.Models
{
    public class ProductoFichaDto
    {
        public long Id { get; set; }
        public string Codigo { get; set; } = "";
        public long ProductoId { get; set; }
        public string ProductoNombre { get; set; } = "";
        public long ProveedorId { get; set; }
        public string ProveedorRazonSocial { get; set; } = "";
        public decimal CostoUnitario { get; set; }
        public int CantidadTotal { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaHoraCreacion { get; set; }
        public List<ProductoFichaLoteDto> Lotes { get; set; } = [];
    }

    public class ProductoFichaLoteDto
    {
        public long Id { get; set; }
        public string NumeroLote { get; set; } = "";
        public int CantidadActual { get; set; }
        public int CantidadInicial { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal CostoUnitario { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaHoraCreacion { get; set; }
    }

    public class ProductoFichaTrackingDto
    {
        public long Id { get; set; }
        public string Operacion { get; set; } = "";
        public int Cantidad { get; set; }
        public int CantidadAnterior { get; set; }
        public int CantidadNueva { get; set; }
        public DateTime FechaOperacion { get; set; }
        public string UsuarioNombre { get; set; } = "";
        public string? Notas { get; set; }
    }

    public class CreateProductoFichaModel
    {
        public long ProductoId { get; set; }
        public long ProveedorId { get; set; }
        public decimal CostoUnitario { get; set; }
        public string NumeroLote { get; set; } = "";
        public int Cantidad { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string? Observaciones { get; set; }
    }

    public class UpdateProductoFichaModel
    {
        public long Id { get; set; }
        public decimal CostoUnitario { get; set; }
        public string? Observaciones { get; set; }
    }

    public class AddProductoFichaLoteModel
    {
        public long ProductoFichaId { get; set; }
        public string NumeroLote { get; set; } = "";
        public int Cantidad { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal CostoUnitario { get; set; }
        public string? Observaciones { get; set; }
    }

    public class GetNextSequentialModel
    {
        public int Secuencial { get; set; }
    }

    public class CreateSolicitudAbastecimientoModel
    {
        public long ProductoFichaId { get; set; }
        public DateTime FechaEntregaSolicitada { get; set; }
        public int CantidadSolicitada { get; set; }
    }

    public class SolicitudAbastecimientoDto
    {
        public long Id { get; set; }
        public long ProductoFichaId { get; set; }
        public string CodigoFicha { get; set; } = "";
        public string ProductoNombre { get; set; } = "";
        public string ProveedorRazonSocial { get; set; } = "";
        public string SolicitanteNombre { get; set; } = "";
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaEntregaSolicitada { get; set; }
        public int CantidadSolicitada { get; set; }
        public int StockAlMomento { get; set; }
        public bool CorreoEnviado { get; set; }
    }

    public class ProductoFichaKardexDto
    {
        public long Id { get; set; }
        public DateTime FechaOperacion { get; set; }
        public string UsuarioNombre { get; set; } = "";
        public string TipoOperacion { get; set; } = "";
        public int Cantidad { get; set; }
        public int CantidadAnterior { get; set; }
        public int CantidadNueva { get; set; }
        public string? NumeroLote { get; set; }
        public string? Notas { get; set; }
    }
}
