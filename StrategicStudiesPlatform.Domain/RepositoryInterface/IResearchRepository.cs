using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Domain.RepositoryInterface
{
    public interface IResearchRepository
    {
        Task<IEnumerable<Research>> GetAllAsync();
        Task<Research?> GetByIdAsync(int id);
        Task AddAsync(Research research);
        Task<Research> UpdateAsync(Research research);
        Task<bool> DeleteAsync(int id);

        Task IncrementViewCountAsync(int id);

    }
}
