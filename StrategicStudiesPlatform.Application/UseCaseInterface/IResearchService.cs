
using StrategicStudiesPlatform.Application.DTOs.ResearchDto;

namespace StrategicStudiesPlatform.Application.UseCaseInterface
{
    public interface IResearchService
    {
        Task<IEnumerable<ResearchReadDto>> GetAllAsync();
        Task<ResearchReadDto?> GetByIdAsync(int id);
        Task<ResearchReadDto> CreateAsync(ResearchCreateDto dto);
        Task<ResearchReadDto> UpdateAsync(int id, ResearchUpdateDto dto);
        Task<bool> DeleteAsync(int id);


        Task IncrementViewAsync(int id);


    }
}
