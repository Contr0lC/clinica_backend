using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Proveedor;
using Infrastructure.Data.Interfaces.Proveedor;

namespace Infrastructure.Data.Repositories.Proveedor
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public ProveedorRepository(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<ProveedorEntity> AddAsync(ProveedorEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);
            await _context.Proveedores.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<ProveedorEntity?> UpdateAsync(ProveedorEntity entity)
        {
            var existing = await _context.Proveedores.FirstOrDefaultAsync(p => p.Id == entity.Id && p.Activo);
            if (existing == null)
                return null;

            existing.RazonSocial = entity.RazonSocial;
            existing.Direccion = entity.Direccion;
            existing.CorreoElectronico = entity.CorreoElectronico;
            existing.Telefono = entity.Telefono;
            existing.PersonaResponsable = entity.PersonaResponsable;
            existing.Ruc = entity.Ruc;
            existing.Observaciones = entity.Observaciones;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.Proveedores.FindAsync(id);
            if (entity != null)
            {
                _userAccess.SetAudit(entity, AuditOperation.Delete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ProveedorEntity?> GetByIdAsync(long id)
        {
            return await _context.Proveedores
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.Activo);
        }

        public async Task<IEnumerable<ProveedorEntity>> GetAllAsync()
        {
            return await _context.Proveedores
                .AsNoTracking()
                .Where(p => p.Activo)
                .OrderBy(p => p.RazonSocial)
                .ToListAsync();
        }

        public async Task<PagedResult<ProveedorEntity>> GetPagedAsync(PagedRequest<string> request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            var search = request.Filter;

            var query = _context.Proveedores.AsNoTracking().Where(p => p.Activo);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLowerInvariant();
                query = query.Where(p =>
                    p.RazonSocial.ToLower().Contains(term) ||
                    (p.Ruc != null && p.Ruc.ToLower().Contains(term)) ||
                    (p.CorreoElectronico != null && p.CorreoElectronico.ToLower().Contains(term)) ||
                    (p.PersonaResponsable != null && p.PersonaResponsable.ToLower().Contains(term)));
            }

            var ordered = query.OrderBy(p => p.RazonSocial);
            var total = await ordered.CountAsync();
            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ProveedorEntity>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
