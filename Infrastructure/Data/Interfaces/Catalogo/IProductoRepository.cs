using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Catalogo;

namespace Infrastructure.Data.Interfaces.Catalogo
{
    public interface IProductoRepository : IRepository<ProductoEntity>
    {
        Task<PagedResult<ProductoEntity>> GetPagedAsync(PagedRequest<string> request);
        Task<bool> ExistsNombreEnCategoriaAsync(string nombre, long categoriaId);
    }
}
