using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Interfaces.Productos;

namespace Infrastructure.Data.Repositories.Productos
{
    public class SolicitudAbastecimientoRepository : ISolicitudAbastecimientoRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public SolicitudAbastecimientoRepository(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<ProductoFichaSolicitudAbastecimientoEntity> AddAsync(ProductoFichaSolicitudAbastecimientoEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);
            await _context.ProductoFichaSolicitudAbastecimientos.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IReadOnlyList<ProductoFichaSolicitudAbastecimientoEntity>> GetAllAsync()
        {
            return await _context.ProductoFichaSolicitudAbastecimientos
                .AsNoTracking()
                .Where(s => s.Activo)
                .OrderByDescending(s => s.FechaHoraCreacion)
                .ToListAsync();
        }

        public async Task<ProductoFichaSolicitudAbastecimientoEntity?> GetByIdAsync(long id)
        {
            return await _context.ProductoFichaSolicitudAbastecimientos
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id && s.Activo);
        }

        public async Task UpdateCorreoEnviadoAsync(long id, bool enviado)
        {
            var entity = await _context.ProductoFichaSolicitudAbastecimientos
                .FirstOrDefaultAsync(s => s.Id == id && s.Activo);
            if (entity == null)
                return;

            entity.CorreoEnviado = enviado;
            _userAccess.SetAudit(entity, AuditOperation.Update);
            await _context.SaveChangesAsync();
        }
    }
}
