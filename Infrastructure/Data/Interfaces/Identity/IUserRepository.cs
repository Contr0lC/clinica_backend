using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Infrastructure.Data.Entities.Identity;

namespace Infrastructure.Data.Interfaces.Identity
{
    public interface IUserRepository : IRepository<UserEntity>
    {
        Task<UserEntity?> GetByEmailAsync(string email);
        Task<UserEntity?> GetByNombreUsuarioAsync(string nombreUsuario);
        Task<UserEntity?> GetByIdentificationAsync(string identification);
        Task<PagedResult<UserEntity>> GetPagedAsync(PagedRequest<string> request);
    }
}
