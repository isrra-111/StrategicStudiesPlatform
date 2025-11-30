
using Microsoft.EntityFrameworkCore;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;
using StrategicStudiesPlatform.Infarstructure.DatabaseContext;

namespace StrategicStudiesPlatform.Infarstructure.RepositoryImplementation
{
    public class ResearchRepository : IResearchRepository
    {
        private readonly AppDbContext _dbContext;

        public ResearchRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
            
        }

        public async Task AddAsync(Research research)
        {
            research.CreatedAt = DateTime.UtcNow;

            await _dbContext.Researches.AddAsync(research);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _dbContext.Researches.FindAsync(id);

            if (existing == null)
                return false;

            _dbContext.Researches.Remove(existing);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Research>> GetAllAsync()
        {
            return await _dbContext.Researches
               .Include(r => r.Category)
               .Include(r => r.Contributor)
               .ToListAsync();
        }

        public async Task<Research?> GetByIdAsync(int id)
        {
            return await _dbContext.Researches
               .Include(r => r.Category)
               .Include(r => r.Contributor)
               .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Research> UpdateAsync(Research research)
        {
            research.UpdatedAt = DateTime.UtcNow;

            _dbContext.Researches.Update(research);
            await _dbContext.SaveChangesAsync();

            return research;
        }
        public async Task IncrementViewCountAsync(int id)
        {
            var research = await _dbContext.Researches.FindAsync(id);
            if (research != null)
            {
                research.ViewCount++;
                await _dbContext.SaveChangesAsync();
            }
        }

      
    }
}
