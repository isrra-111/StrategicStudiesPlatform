
using Microsoft.EntityFrameworkCore;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;
using StrategicStudiesPlatform.Infarstructure.DatabaseContext;

namespace StrategicStudiesPlatform.Infarstructure.RepositoryImplementation
{
    public class AnalysisRepository : IAnalysisRepository
    {
        private readonly AppDbContext _dbContext;
        public AnalysisRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Analysis analysis)
        {
            analysis.CreatedAt = DateTime.UtcNow;

            await _dbContext.Analyses.AddAsync(analysis);
            await _dbContext.SaveChangesAsync();

        }

        public async Task<bool> DeleteAsync(int id)
        {

            var existing = await _dbContext.Analyses.FindAsync(id);

            if (existing == null)
                return false;

            _dbContext.Analyses.Remove(existing);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Analysis>> GetAllAsync()
        {

            return await _dbContext.Analyses
              .Include(r => r.Category)
              .Include(r => r.Contributor)
              .ToListAsync();
        }

        public async Task<Analysis?> GetByIdAsync(int id)
        {
            return await _dbContext.Analyses
           .Include(r => r.Category)
           .Include(r => r.Contributor)
           .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Analysis> UpdateAsync(Analysis analysis)
        {
            analysis.UpdatedAt = DateTime.UtcNow;

            _dbContext.Analyses.Update(analysis);
            await _dbContext.SaveChangesAsync();

            return analysis;

        }

        public async Task IncrementViewCountAsync(int id)
        {
            var analysis = await _dbContext.Analyses.FindAsync(id);
            if (analysis != null)
            {
                analysis.ViewCount++;
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
