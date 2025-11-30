
using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Domain.RepositoryInterface
{
    public interface IAnalysisRepository
    {
        Task<IEnumerable<Analysis>> GetAllAsync();
        Task<Analysis?> GetByIdAsync(int id);
        Task AddAsync(Analysis analysis);
        Task<Analysis> UpdateAsync(Analysis analysis);
        Task<bool> DeleteAsync(int id);
        Task IncrementViewCountAsync(int id);


    }
}
