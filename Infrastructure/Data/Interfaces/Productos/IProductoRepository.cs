using Infrastructure.Common.Requests;
using Infrastructure.Data.Interfaces;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Productos;

namespace Infrastructure.Data.Interfaces.Productos
{
    public interface IProductoRepository : IRepository<ProductoEntity>
    {
        Task<PagedResult<ProductoEntity>> GetPagedAsync(PagedRequest<string> request);

        Task<bool> ExistsNombreEnCategoriaAsync(string nombre, long categoriaId);
    }
}
