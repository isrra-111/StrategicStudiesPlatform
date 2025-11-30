
using StrategicStudiesPlatform.Application.DTOs.SummaryDTOs;

namespace StrategicStudiesPlatform.Application.UseCaseInterface
{
    public interface ISummaryService
    {
        Task<IEnumerable<SummaryReadDto>> GetAllAsync();
        Task<SummaryReadDto?> GetByIdAsync(int id);
        Task<SummaryReadDto> CreateAsync(SummaryCreateDto dto);
        Task<SummaryReadDto> UpdateAsync(int id, SummaryUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
