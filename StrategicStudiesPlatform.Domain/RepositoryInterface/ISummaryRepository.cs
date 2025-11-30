using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Domain.RepositoryInterface
{
    public interface ISummaryRepository
    {
        Task<IEnumerable<Summary>> GetAllAsync();
        Task<Summary> GetByIdAsync(int id);
        Task<Summary> AddAsync(Summary summary);
        Task<Summary> UpdateAsync(Summary summary);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Summary>> GetByCategoryAsync(int categoryId);

    }
}
