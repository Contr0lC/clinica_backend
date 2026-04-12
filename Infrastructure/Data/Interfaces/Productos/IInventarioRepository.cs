using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Productos;

namespace Infrastructure.Data.Interfaces.Productos
{
    public interface IInventarioRepository : IRepository<InventarioEntity>
    {
        Task<PagedResult<InventarioEntity>> GetPagedAsync(PagedRequest<string> request);
        Task<int> GetNextSequentialAsync(string prefix);
        Task<InventarioEntity?> GetByIdWithDetallesAsync(long id);
        Task<InventarioDetalleEntity?> GetDetalleByIdAsync(long id);
        Task<InventarioDetalleEntity?> UpdateDetalleAsync(InventarioDetalleEntity entity);
        Task UpdateDetallesRangeAsync(IEnumerable<InventarioDetalleEntity> detalles);
    }
}
