using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Interfaces.Catalogo;

namespace Infrastructure.Data.Repositories.Catalogo
{
    public class TipoRepository : ITipoRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public TipoRepository(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<TipoEntity> AddAsync(TipoEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);
            await _context.Tipos.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TipoEntity?> UpdateAsync(TipoEntity entity)
        {
            var existing = await _context.Tipos.FirstOrDefaultAsync(t => t.Id == entity.Id && t.Activo);
            if (existing == null)
                return null;

            existing.Nombre = entity.Nombre;
            existing.Descripcion = entity.Descripcion;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.Tipos.FindAsync(id);
            if (entity != null)
            {
                _userAccess.SetAudit(entity, AuditOperation.Delete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<TipoEntity?> GetByIdAsync(long id)
        {
            return await _context.Tipos
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.Activo);
        }

        public async Task<IEnumerable<TipoEntity>> GetAllAsync()
        {
            return await _context.Tipos
                .AsNoTracking()
                .Where(t => t.Activo)
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<bool> ExistsNombreAsync(string nombre, long? excludeTipoId)
        {
            var normalized = nombre.Trim().ToLowerInvariant();
            var query = _context.Tipos.AsNoTracking()
                .Where(t => t.Activo && t.Nombre.ToLower() == normalized);

            if (excludeTipoId is long ex)
                query = query.Where(t => t.Id != ex);

            return await query.AnyAsync();
        }
    }
}
