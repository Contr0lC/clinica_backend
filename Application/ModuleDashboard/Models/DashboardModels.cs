using System;
using System.Collections.Generic;

namespace Application.ModuleDashboard.Models
{
    public class DashboardResumenDto
    {
        public int FichasActivas { get; set; }
        public int TotalUnidadesAprobadas { get; set; }
        public int ProveedoresActivos { get; set; }
        public int StockCritico { get; set; }
        public List<DashboardTrackingActividadDto> ActividadReciente { get; set; } = new();
    }

    public class DashboardTrackingActividadDto
    {
        public long TrackingId { get; set; }
        public string TipoMovimiento { get; set; } = string.Empty;
        public string ProductoNombre { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public string Notas { get; set; } = string.Empty;
    }
}
