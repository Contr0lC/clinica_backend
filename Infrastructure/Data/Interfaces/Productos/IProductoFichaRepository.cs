using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Productos;

namespace Infrastructure.Data.Interfaces.Productos
{
    public interface IProductoFichaRepository
    {
        Task<ProductoFichaEntity> AddAsync(ProductoFichaEntity entity);

        Task<PagedResult<ProductoFichaEntity>> GetPagedAsync(PagedRequest<string> request);
    }
}
