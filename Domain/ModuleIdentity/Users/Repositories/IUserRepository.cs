using Domain.Shared.Repositories;
using Domain.ModuleIdentity.Users.Models;

namespace Domain.ModuleIdentity.Users.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdentificationAsync(string identification);
        Task<User?> GetByIdIncludingInactiveAsync(Guid id);
        Task ActivateAsync(Guid id);
        Task ActivateRangeAsync(List<Guid> ids);
        IQueryable<User> QueryInactive();
    }
}
