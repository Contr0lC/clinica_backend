using Infrastructure.Common.Requests;
using Infrastructure.Data.Interfaces;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Proveedor;

namespace Infrastructure.Data.Interfaces.Proveedor
{
    public interface IProveedorRepository : IRepository<ProveedorEntity>
    {
        Task<PagedResult<ProveedorEntity>> GetPagedAsync(PagedRequest<string> request);
    }
}
