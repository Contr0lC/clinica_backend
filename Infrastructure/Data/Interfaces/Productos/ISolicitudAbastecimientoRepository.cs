using Infrastructure.Data.Entities.Productos;

namespace Infrastructure.Data.Interfaces.Productos
{
    public interface ISolicitudAbastecimientoRepository
    {
        Task<ProductoFichaSolicitudAbastecimientoEntity> AddAsync(ProductoFichaSolicitudAbastecimientoEntity entity);
        Task<IReadOnlyList<ProductoFichaSolicitudAbastecimientoEntity>> GetAllAsync();
        Task UpdateCorreoEnviadoAsync(long id, bool enviado);
    }
}
