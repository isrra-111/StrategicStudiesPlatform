
using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Domain.RepositoryInterface
{
    public interface ITranslationRepository
    {
        Task<IEnumerable<Translation>> GetAllAsync();
        Task<Translation?> GetByIdAsync(int id);
        Task AddAsync(Translation translation);
        Task<Translation> UpdateAsync(Translation translation);
        Task<bool> DeleteAsync(int id);

    }
}
