using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Interfaces.Productos;

namespace Infrastructure.Data.Repositories.Productos
{
    public class ProductoFichaRepository : IProductoFichaRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public ProductoFichaRepository(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<ProductoFichaEntity> AddAsync(ProductoFichaEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);
            
            // Auditar también los lotes (entidades hijo)
            foreach (var lote in entity.Lotes)
            {
                _userAccess.SetAudit(lote, AuditOperation.Add);
            }
            
            await _context.ProductoFichas.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<PagedResult<ProductoFichaEntity>> GetPagedAsync(PagedRequest<string> request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            var search = request.Filter;

            var query = _context.ProductoFichas
                .AsNoTracking()
                .Include(f => f.Producto)
                .Include(f => f.Proveedor)
                .Where(f => f.Activo);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLowerInvariant();
                query = query.Where(f =>
                    (f.Codigo != null && f.Codigo.ToLower().Contains(term)) ||
                    (f.Observaciones != null && f.Observaciones.ToLower().Contains(term)) ||
                    (f.Producto != null && f.Producto.Nombre.ToLower().Contains(term)) ||
                    (f.Proveedor != null && f.Proveedor.RazonSocial.ToLower().Contains(term)));
            }

            var ordered = query.OrderByDescending(f => f.Id);
            var total = await ordered.CountAsync();
            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ProductoFichaEntity>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ProductoFichaEntity?> GetByIdAsync(long id)
        {
            return await _context.ProductoFichas
                .AsNoTracking()
                .Include(f => f.Producto)
                .Include(f => f.Proveedor)
                .Include(f => f.Lotes)
                .Include(f => f.Trackings)
                .FirstOrDefaultAsync(f => f.Id == id && f.Activo);
        }

        public async Task<ProductoFichaEntity?> GetByCodigoAsync(string codigo)
        {
            return await _context.ProductoFichas
                .AsNoTracking()
                .Include(f => f.Producto)
                .Include(f => f.Proveedor)
                .FirstOrDefaultAsync(f => f.Codigo == codigo && f.Activo);
        }

        public async Task<int> GetNextSequentialAsync(string codigoCategoria)
        {
            var prefix = codigoCategoria;
            
            var codigos = await _context.ProductoFichas
                .AsNoTracking()
                .Where(f => f.Codigo.StartsWith(prefix))
                .Select(f => f.Codigo.Substring(prefix.Length))
                .ToListAsync();
            
            var maxSeq = codigos
                .DefaultIfEmpty("0")
                .Select(f => int.Parse(f))
                .Max();
            
            return maxSeq + 1;
        }

        public async Task<ProductoFichaEntity?> UpdateAsync(ProductoFichaEntity entity)
        {
            var existing = await _context.ProductoFichas.FirstOrDefaultAsync(f => f.Id == entity.Id && f.Activo);
            if (existing == null)
                return null;

            existing.CostoUnitario = entity.CostoUnitario;
            existing.CantidadTotal = entity.CantidadTotal;
            existing.Observaciones = entity.Observaciones;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.ProductoFichas.FindAsync(id);
            if (entity != null)
            {
                _userAccess.SetAudit(entity, AuditOperation.Delete);
                await _context.SaveChangesAsync();
            }
        }

        public Task<IEnumerable<ProductoFichaEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}
