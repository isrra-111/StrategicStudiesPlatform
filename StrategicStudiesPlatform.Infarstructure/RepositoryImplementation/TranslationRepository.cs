
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;
using StrategicStudiesPlatform.Infarstructure.DatabaseContext;

namespace StrategicStudiesPlatform.Infarstructure.RepositoryImplementation
{
    public class TranslationRepository : ITranslationRepository
    {
        private readonly AppDbContext _dbContext;

        public TranslationRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
            
        }

        public async Task AddAsync(Translation translation)
        {
            translation.CreatedAt = DateTime.UtcNow;

            await _dbContext.Translations.AddAsync(translation);
            await _dbContext.SaveChangesAsync();

        }

        public async Task<bool> DeleteAsync(int id)
        {

            var existing = await _dbContext.Translations.FindAsync(id);

            if (existing == null)
                return false;

            _dbContext.Translations.Remove(existing);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Translation>> GetAllAsync()
        {
            return await _dbContext.Translations
            .Include(r => r.Category)
            .Include(r => r.Contributor)
            .ToListAsync();
        }

        public async Task<Translation?> GetByIdAsync(int id)
        {
            return await _dbContext.Translations
          .Include(r => r.Category)
          .Include(r => r.Contributor)
          .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Translation> UpdateAsync(Translation translation)
        {
            translation.UpdatedAt = DateTime.UtcNow;

            _dbContext.Translations.Update(translation);
            await _dbContext.SaveChangesAsync();

            return translation;
        }
    }
}
