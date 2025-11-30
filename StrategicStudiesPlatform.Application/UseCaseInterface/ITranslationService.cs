
using StrategicStudiesPlatform.Application.DTOs.TranslationDTOs;

namespace StrategicStudiesPlatform.Application.UseCaseInterface
{
    public interface ITranslationService
    {
        Task<IEnumerable<TranslationReadDto>> GetAllAsync();
        Task<TranslationReadDto?> GetByIdAsync(int id);
        Task<TranslationReadDto> CreateAsync(TranslationCreateDto dto);
        Task<TranslationReadDto> UpdateAsync(int id, TranslationUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
