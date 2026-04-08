using Infrastructure.Data.Entities.Productos;

namespace Infrastructure.Data.Interfaces.Productos
{
    public interface ISolicitudAbastecimientoRepository
    {
        Task<ProductoFichaSolicitudAbastecimientoEntity> AddAsync(ProductoFichaSolicitudAbastecimientoEntity entity);
        Task<IReadOnlyList<ProductoFichaSolicitudAbastecimientoEntity>> GetAllAsync();
        Task<ProductoFichaSolicitudAbastecimientoEntity?> GetByIdAsync(long id);
        Task UpdateCorreoEnviadoAsync(long id, bool enviado);
    }
}
