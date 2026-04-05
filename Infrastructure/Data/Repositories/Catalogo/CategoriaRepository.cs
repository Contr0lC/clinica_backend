using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Interfaces.Catalogo;

namespace Infrastructure.Data.Repositories.Catalogo
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public CategoriaRepository(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<CategoriaEntity> AddAsync(CategoriaEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);
            await _context.Categorias.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<CategoriaEntity?> UpdateAsync(CategoriaEntity entity)
        {
            var existing = await _context.Categorias.FirstOrDefaultAsync(t => t.Id == entity.Id && t.Activo);
            if (existing == null)
                return null;

            existing.Nombre = entity.Nombre;
            existing.Codigo = entity.Codigo;
            existing.Descripcion = entity.Descripcion;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.Categorias.FindAsync(id);
            if (entity != null)
            {
                _userAccess.SetAudit(entity, AuditOperation.Delete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<CategoriaEntity?> GetByIdAsync(long id)
        {
            return await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.Activo);
        }

        public async Task<IEnumerable<CategoriaEntity>> GetAllAsync()
        {
            return await _context.Categorias
                .AsNoTracking()
                .Where(t => t.Activo)
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<bool> ExistsNombreAsync(string nombre, long? excludeCategoriaId)
        {
            var normalized = nombre.Trim().ToLowerInvariant();
            var query = _context.Categorias.AsNoTracking()
                .Where(t => t.Activo && t.Nombre.ToLower() == normalized);

            if (excludeCategoriaId is long ex)
                query = query.Where(t => t.Id != ex);

            return await query.AnyAsync();
        }

        public async Task<bool> ExistsCodigoAsync(string codigo, long? excludeCategoriaId)
        {
            var normalized = codigo.Trim().ToUpperInvariant();
            var query = _context.Categorias.AsNoTracking()
                .Where(t => t.Activo && t.Codigo.ToUpper() == normalized);

            if (excludeCategoriaId is long ex)
                query = query.Where(t => t.Id != ex);

            return await query.AnyAsync();
        }

        public async Task<PagedResult<CategoriaEntity>> GetPagedAsync(PagedRequest<string> request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            var search = request.Filter;

            var query = _context.Categorias
                .AsNoTracking()
                .Where(t => t.Activo);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(t =>
                    EF.Functions.Like(t.Nombre, $"%{term}%") ||
                    (t.Descripcion != null && EF.Functions.Like(t.Descripcion, $"%{term}%")));
            }

            var ordered = query.OrderBy(t => t.Nombre);
            var total = await ordered.CountAsync();
            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<CategoriaEntity>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
