using Application.ModuleDashboard.Models;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Application.ModuleDashboard.Services
{
    public interface IDashboardAppService
    {
        Task<DashboardResumenDto> GetResumenAsync();
    }

    public class DashboardAppService : IDashboardAppService
    {
        private readonly ApplicationDbContext _context;

        public DashboardAppService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardResumenDto> GetResumenAsync()
        {
            var fichasActivas = await _context.ProductoFichas.CountAsync(f => f.Activo);
            
            var totalUnidades = await _context.ProductoFichaLotes
                .Where(l => l.Activo)
                .SumAsync(l => l.CantidadActual);

            var proveedoresActivos = await _context.Proveedores.CountAsync(p => p.Activo);

            var stockCriticoList = await _context.ProductoFichas
                .Where(f => f.Activo)
                .ToListAsync();
            
            int stockCriticoCount = stockCriticoList.Count(f => f.CantidadTotal <= 5);

            var trackingReciente = await _context.ProductoFichaTrackings
                .Include(t => t.ProductoFicha)
                .ThenInclude(f => f.Producto)
                .OrderByDescending(t => t.FechaHoraCreacion)
                .Take(5)
                .Select(t => new DashboardTrackingActividadDto
                {
                    TrackingId = t.Id,
                    TipoMovimiento = t.Operacion.ToString(),
                    ProductoNombre = t.ProductoFicha.Producto != null ? t.ProductoFicha.Producto.Nombre : "Desconocido",
                    FechaHora = t.FechaHoraCreacion,
                    Usuario = string.IsNullOrWhiteSpace(t.UsuarioNombre) ? "Sistema" : t.UsuarioNombre,
                    Cantidad = t.Cantidad,
                    Notas = t.Notas ?? ""
                })
                .ToListAsync();

            return new DashboardResumenDto
            {
                FichasActivas = fichasActivas,
                TotalUnidadesAprobadas = totalUnidades,
                ProveedoresActivos = proveedoresActivos,
                StockCritico = stockCriticoCount,
                ActividadReciente = trackingReciente
            };
        }
    }
}
