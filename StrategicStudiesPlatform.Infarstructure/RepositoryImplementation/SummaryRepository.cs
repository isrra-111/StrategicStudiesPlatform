
using Microsoft.EntityFrameworkCore;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;
using StrategicStudiesPlatform.Infarstructure.DatabaseContext;

namespace StrategicStudiesPlatform.Infarstructure.RepositoryImplementation
{
    public class SummaryRepository : ISummaryRepository
    {
        private readonly AppDbContext _dbContext;

        public SummaryRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Summary> AddAsync(Summary summary)
        {
            summary.CreatedAt= DateTime.UtcNow;
             _dbContext.Add(summary);
            await _dbContext.SaveChangesAsync();

              await _dbContext.Entry(summary).Reference(r =>r.Category).LoadAsync();
            return summary;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _dbContext.Summaries.FindAsync(id);
            if (existing == null)
            {
                return false;
            }
            _dbContext.Remove(existing);
            return true;

        }

        public async Task<IEnumerable<Summary>> GetAllAsync()
        {
            return await _dbContext.Summaries
                .Include(r => r.Category)
                .Include(r => r.Contributor)
                .ToListAsync();
        }

        public async Task<IEnumerable<Summary>> GetByCategoryAsync(int categoryId)
        {
             return await _dbContext.Summaries
                 .Where(r => r.CategoryId == categoryId)
                .Include(r => r.Contributor)
                .Include(r => r.Category)
                .ToListAsync();
        }

        public async Task<Summary> GetByIdAsync(int id)
        {
            return await _dbContext.Summaries
                .Include(r => r.Category)
                .Include(r => r.Contributor)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Summary> UpdateAsync(Summary summary)
        {
            summary.UpdatedAt= DateTime.UtcNow;
            _dbContext.Summaries.Update(summary);

            await _dbContext.SaveChangesAsync();
            await _dbContext.Entry(summary).Reference(s =>s.Category).LoadAsync();


            return summary;
        }
    }
}
