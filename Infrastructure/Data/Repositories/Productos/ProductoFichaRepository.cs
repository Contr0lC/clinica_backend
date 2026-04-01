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
                    (f.NumeroLote != null && f.NumeroLote.ToLower().Contains(term)) ||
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
    }
}
