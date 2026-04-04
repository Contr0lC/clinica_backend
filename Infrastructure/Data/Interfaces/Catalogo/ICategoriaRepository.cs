using Infrastructure.Data.Interfaces;
using Infrastructure.Data.Entities.Catalogo;

namespace Infrastructure.Data.Interfaces.Catalogo
{
    public interface ICategoriaRepository : IRepository<CategoriaEntity>
    {
        Task<bool> ExistsNombreAsync(string nombre, long? excludeCategoriaId);
    }
}
