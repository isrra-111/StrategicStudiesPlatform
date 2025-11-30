
using Microsoft.EntityFrameworkCore;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;
using StrategicStudiesPlatform.Infarstructure.DatabaseContext;

namespace StrategicStudiesPlatform.Infarstructure.RepositoryImplementation
{
    public class ReportRepository : IReportRepository
    {
        private readonly AppDbContext _dbContext;

        public ReportRepository(AppDbContext dbContext)
        {
            _dbContext= dbContext;
        }

        public async Task AddAsync(Report report)
        {
            report.CreatedAt = DateTime.UtcNow;

            await _dbContext.Reports.AddAsync(report);
            await _dbContext.SaveChangesAsync();

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _dbContext.Reports.FindAsync(id);

            if (existing == null)
                return false;

            _dbContext.Reports.Remove(existing);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Report>> GetAllAsync()
        {
            return await _dbContext.Reports
              .Include(r => r.Category)
              .Include(r => r.Contributor)
              .ToListAsync();
        }

        public async Task<Report?> GetByIdAsync(int id)
        {
            return await _dbContext.Reports
             .Include(r => r.Category)
             .Include(r => r.Contributor)
             .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Report> UpdateAsync(Report report)
        {

            report.UpdatedAt = DateTime.UtcNow;

            _dbContext.Reports.Update(report);
            await _dbContext.SaveChangesAsync();

            return report;
        }
        public async Task IncrementViewCountAsync(int id)
        {
            var report = await _dbContext.Reports.FindAsync(id);
            if (report != null)
            {
                report.ViewCount++;
                await _dbContext.SaveChangesAsync();
            }
        }

      
    }
}
