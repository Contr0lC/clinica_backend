using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Interfaces.Productos;

namespace Infrastructure.Data.Repositories.Productos
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public ProductoRepository(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<ProductoEntity> AddAsync(ProductoEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);
            await _context.Productos.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<ProductoEntity?> UpdateAsync(ProductoEntity entity)
        {
            var existing = await _context.Productos.FirstOrDefaultAsync(p => p.Id == entity.Id && p.Activo);
            if (existing == null)
                return null;

            existing.CategoriaId = entity.CategoriaId;
            existing.Nombre = entity.Nombre;
            existing.Descripcion = entity.Descripcion;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.Productos.FindAsync(id);
            if (entity != null)
            {
                _userAccess.SetAudit(entity, AuditOperation.Delete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ProductoEntity?> GetByIdAsync(long id)
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id && p.Activo);
        }

        public async Task<IEnumerable<ProductoEntity>> GetAllAsync()
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Activo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<bool> ExistsNombreEnCategoriaAsync(string nombre, long categoriaId)
        {
            var normalized = nombre.Trim().ToLowerInvariant();
            return await _context.Productos.AsNoTracking()
                .AnyAsync(p => p.Activo && p.CategoriaId == categoriaId && p.Nombre.ToLower() == normalized);
        }

        public async Task<PagedResult<ProductoEntity>> GetPagedAsync(PagedRequest<string> request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            var search = request.Filter;

            var query = _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Activo);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLowerInvariant();
                query = query.Where(p =>
                    p.Nombre.ToLower().Contains(term) ||
                    (p.Descripcion != null && p.Descripcion.ToLower().Contains(term)));
            }

            var ordered = query.OrderBy(p => p.Categoria!.Nombre).ThenBy(p => p.Nombre);
            var total = await ordered.CountAsync();
            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ProductoEntity>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
