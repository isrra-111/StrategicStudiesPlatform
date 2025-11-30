using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Domain.RepositoryInterface
{
    public interface IReportRepository
    {
        Task<IEnumerable<Report>> GetAllAsync();
        Task<Report?> GetByIdAsync(int id);
        Task AddAsync(Report report);
        Task<Report> UpdateAsync(Report report);
        Task<bool> DeleteAsync(int id);

        Task IncrementViewCountAsync(int id);

    }
}
