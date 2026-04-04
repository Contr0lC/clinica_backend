using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Catalogo;

namespace Infrastructure.Data.Interfaces.Catalogo
{
    public interface IProveedorRepository : IRepository<ProveedorEntity>
    {
        Task<PagedResult<ProveedorEntity>> GetPagedAsync(PagedRequest<string> request);
    }
}
