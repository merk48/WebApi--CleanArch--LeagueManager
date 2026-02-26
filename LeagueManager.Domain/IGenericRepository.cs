using LeagueManager.Domain.Countries;

namespace LeagueManager.Domain
{
    public interface IGenericRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task<T?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<bool> ExistsAsync(int id);
        Task DeleteAsync(T entity);
        Task<int> CommitAsync();
    }
}
