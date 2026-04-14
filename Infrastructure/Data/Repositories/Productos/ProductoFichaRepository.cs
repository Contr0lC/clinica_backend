using Infrastructure.Data.Enums;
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
                var term = search.Trim();
                query = query.Where(f =>
                    (f.Codigo != null && EF.Functions.Like(f.Codigo, $"%{term}%")) ||
                    (f.Observaciones != null && EF.Functions.Like(f.Observaciones, $"%{term}%")) ||
                    (f.Producto != null && f.Producto.Nombre != null && EF.Functions.Like(f.Producto.Nombre, $"%{term}%")) ||
                    (f.Proveedor != null && f.Proveedor.RazonSocial != null && EF.Functions.Like(f.Proveedor.RazonSocial, $"%{term}%")));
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

        public async Task<ProductoFichaEntity?> AddLoteAsync(ProductoFichaLoteEntity lote)
        {
            var productoFichaId = lote.ProductoFichaId;
            var ficha = await _context.ProductoFichas
                .Include(f => f.Lotes)
                .FirstOrDefaultAsync(f => f.Id == productoFichaId && f.Activo);
            if (ficha == null)
                return null;

            var cantidadAntes = ficha.CantidadTotal;

            _userAccess.SetAudit(lote, AuditOperation.Add);
            ficha.Lotes.Add(lote);
            ficha.CantidadTotal += lote.CantidadInicial;
            _userAccess.SetAudit(ficha, AuditOperation.Update);
            await _context.SaveChangesAsync();

            var user = _userAccess.GetCurrentUser();
            var tracking = new ProductoFichaTrackingEntity
            {
                ProductoFichaId = productoFichaId,
                ProductoFichaLoteId = lote.Id,
                Operacion = ProductoFichaTrackingOperationEnum.ABASTECIMIENTO,
                Cantidad = lote.CantidadInicial,
                CantidadAnterior = cantidadAntes,
                CantidadNueva = ficha.CantidadTotal,
                FechaOperacion = DateTime.Now,
                UsuarioId = user.Id,
                UsuarioNombre = string.IsNullOrWhiteSpace(user.Names) ? "Usuario" : user.Names,
                Notas = $"Ingreso lote {lote.NumeroLote}"
            };
            _userAccess.SetAudit(tracking, AuditOperation.Add);
            await _context.ProductoFichaTrackings.AddAsync(tracking);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(productoFichaId);
        }

        public async Task<PagedResult<ProductoFichaTrackingEntity>> GetAllTrackingsByFichaPagedAsync(long productoFichaId, int page, int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize > 100 ? 100 : pageSize;

            var query = _context.ProductoFichaTrackings
                .AsNoTracking()
                .Include(t => t.ProductoFichaLote)
                .Where(t => t.Activo && t.ProductoFichaId == productoFichaId)
                .OrderByDescending(t => t.FechaOperacion);

            var total = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ProductoFichaTrackingEntity>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<IReadOnlyList<ProductoFichaEntity>> GetBajoStockAsync(int umbralCantidadMaxima)
        {
            var today = DateTime.Today;
            return await _context.ProductoFichas
                .AsNoTracking()
                .Include(f => f.Producto)
                .Include(f => f.Proveedor)
                .Where(f =>
                    f.Activo
                    && f.CantidadTotal <= umbralCantidadMaxima
                    && !_context.ProductoFichaSolicitudAbastecimientos.Any(s =>
                        s.Activo
                        && s.ProductoFichaId == f.Id
                        && s.FechaEntregaSolicitada.Date >= today))
                .OrderBy(f => f.CantidadTotal)
                .ThenBy(f => f.Id)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<ProductoFichaEntity>> GetFichasParaSolicitudManualAsync(int umbralCantidadMaxima)
        {
            var today = DateTime.Today;
            return await _context.ProductoFichas
                .AsNoTracking()
                .Include(f => f.Producto)
                .Include(f => f.Proveedor)
                .Where(f =>
                    f.Activo
                    && f.CantidadTotal <= umbralCantidadMaxima
                    && !_context.ProductoFichaSolicitudAbastecimientos.Any(s =>
                        s.Activo
                        && s.ProductoFichaId == f.Id
                        && s.FechaEntregaSolicitada.Date >= today))
                .OrderBy(f => f.CantidadTotal)
                .ThenBy(f => f.Id)
                .ToListAsync();
        }

        public async Task AddTrackingAsync(ProductoFichaTrackingEntity tracking)
        {
            _userAccess.SetAudit(tracking, AuditOperation.Add);
            await _context.ProductoFichaTrackings.AddAsync(tracking);
            await _context.SaveChangesAsync();
        }
    }
}
