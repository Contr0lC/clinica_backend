using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Catalogo;

namespace Infrastructure.Data.Interfaces.Catalogo
{
    public interface ICategoriaRepository : IRepository<CategoriaEntity>
    {
        Task<bool> ExistsNombreAsync(string nombre, long? excludeCategoriaId);
        Task<bool> ExistsCodigoAsync(string codigo, long? excludeCategoriaId);
        Task<PagedResult<CategoriaEntity>> GetPagedAsync(PagedRequest<string> request);
    }
}
