using Infrastructure.Data.Interfaces;
using Infrastructure.Data.Entities.Catalogo;

namespace Infrastructure.Data.Interfaces.Catalogo
{
    public interface ITipoRepository : IRepository<TipoEntity>
    {
        Task<bool> ExistsNombreAsync(string nombre, long? excludeTipoId);
    }
}
