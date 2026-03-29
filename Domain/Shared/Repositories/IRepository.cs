using Domain.Shared.Enums;

namespace Domain.Shared.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(Guid id);
        Task DeleteRangeAsync(IEnumerable<Guid> ids);
        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        IQueryable<T> Query();
        Task<byte[]> ExportAsync(IEnumerable<Guid> ids, ExportType exportType);
    }
}
