namespace Application.ModuleProductos.Email;

public sealed record SolicitudAbastecimientoEmailContent(
    string ProveedorRazonSocial,
    string ProductoNombre,
    string SolicitanteNombre,
    DateTime FechaEntregaSolicitada,
    int CantidadSolicitada,
    bool EsRecordatorio);
