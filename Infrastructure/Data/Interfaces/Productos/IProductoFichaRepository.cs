using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Productos;

namespace Infrastructure.Data.Interfaces.Productos
{
    public interface IProductoFichaRepository : IRepository<ProductoFichaEntity>
    {
        Task<PagedResult<ProductoFichaEntity>> GetPagedAsync(PagedRequest<string> request);
        Task<ProductoFichaEntity?> GetByCodigoAsync(string codigo);
        Task<int> GetNextSequentialAsync(string codigoCategoria);
    }
}
