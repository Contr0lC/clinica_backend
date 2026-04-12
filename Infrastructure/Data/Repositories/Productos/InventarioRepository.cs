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
    public class InventarioRepository : IInventarioRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;

        public InventarioRepository(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            _context = context;
            _userAccess = userAccess;
        }

        public async Task<InventarioEntity> AddAsync(InventarioEntity entity)
        {
            _userAccess.SetAudit(entity, AuditOperation.Add);

            foreach (var detalle in entity.Detalles)
            {
                _userAccess.SetAudit(detalle, AuditOperation.Add);
            }

            await _context.Inventarios.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<PagedResult<InventarioEntity>> GetPagedAsync(PagedRequest<string> request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            var search = request.Filter;

            var query = _context.Inventarios
                .AsNoTracking()
                .Include(i => i.Categoria)
                .Where(i => i.Activo);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(i =>
                    (i.Codigo != null && EF.Functions.Like(i.Codigo, $"%{term}%")) ||
                    (i.Observaciones != null && EF.Functions.Like(i.Observaciones, $"%{term}%")) ||
                    (i.Categoria != null && i.Categoria.Nombre != null && EF.Functions.Like(i.Categoria.Nombre, $"%{term}%")));
            }

            var ordered = query.OrderByDescending(i => i.Id);
            var total = await ordered.CountAsync();
            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<InventarioEntity>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<InventarioEntity?> GetByIdAsync(long id)
        {
            return await _context.Inventarios
                .AsNoTracking()
                .Include(i => i.Categoria)
                .FirstOrDefaultAsync(i => i.Id == id && i.Activo);
        }

        public async Task<InventarioEntity?> GetByIdWithDetallesAsync(long id)
        {
            return await _context.Inventarios
                .AsNoTracking()
                .Include(i => i.Categoria)
                .Include(i => i.Detalles.Where(d => d.Activo))
                    .ThenInclude(d => d.ProductoFicha)
                        .ThenInclude(f => f.Producto)
                .Include(i => i.Detalles.Where(d => d.Activo))
                    .ThenInclude(d => d.ProductoFicha)
                        .ThenInclude(f => f.Proveedor)
                .FirstOrDefaultAsync(i => i.Id == id && i.Activo);
        }

        public async Task<int> GetNextSequentialAsync(string prefix)
        {
            var codigos = await _context.Inventarios
                .AsNoTracking()
                .Where(i => i.Codigo.StartsWith(prefix))
                .Select(i => i.Codigo.Substring(prefix.Length))
                .ToListAsync();

            var maxSeq = codigos
                .Where(c => int.TryParse(c, out _))
                .Select(c => int.Parse(c))
                .DefaultIfEmpty(0)
                .Max();

            return maxSeq + 1;
        }

        public async Task<InventarioEntity?> UpdateAsync(InventarioEntity entity)
        {
            var existing = await _context.Inventarios.FirstOrDefaultAsync(i => i.Id == entity.Id && i.Activo);
            if (existing == null) return null;

            existing.Estado = entity.Estado;
            existing.Observaciones = entity.Observaciones;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.Inventarios
                .Include(i => i.Detalles)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (entity != null)
            {
                _userAccess.SetAudit(entity, AuditOperation.Delete);
                foreach (var detalle in entity.Detalles)
                {
                    _userAccess.SetAudit(detalle, AuditOperation.Delete);
                }
                await _context.SaveChangesAsync();
            }
        }

        public Task<IEnumerable<InventarioEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<InventarioDetalleEntity?> GetDetalleByIdAsync(long id)
        {
            return await _context.InventarioDetalles
                .FirstOrDefaultAsync(d => d.Id == id && d.Activo);
        }

        public async Task<InventarioDetalleEntity?> UpdateDetalleAsync(InventarioDetalleEntity entity)
        {
            var existing = await _context.InventarioDetalles.FirstOrDefaultAsync(d => d.Id == entity.Id && d.Activo);
            if (existing == null) return null;

            existing.ConteoFisico = entity.ConteoFisico;
            existing.Diferencia = entity.Diferencia;
            existing.Observaciones = entity.Observaciones;

            _userAccess.SetAudit(existing, AuditOperation.Update);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task UpdateDetallesRangeAsync(IEnumerable<InventarioDetalleEntity> detalles)
        {
            foreach (var detalle in detalles)
            {
                var existing = await _context.InventarioDetalles.FirstOrDefaultAsync(d => d.Id == detalle.Id && d.Activo);
                if (existing != null)
                {
                    existing.ConteoFisico = detalle.ConteoFisico;
                    existing.Diferencia = detalle.Diferencia;
                    existing.Observaciones = detalle.Observaciones;
                    _userAccess.SetAudit(existing, AuditOperation.Update);
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
