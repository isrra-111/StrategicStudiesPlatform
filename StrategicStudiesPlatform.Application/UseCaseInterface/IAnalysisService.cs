
using StrategicStudiesPlatform.Application.DTOs.AnalysisDTOs;


namespace StrategicStudiesPlatform.Application.UseCaseInterface
{
    public interface IAnalysisService
    {
        Task<IEnumerable<AnalysisReadDto>> GetAllAsync();
        Task<AnalysisReadDto?> GetByIdAsync(int id);
        Task<AnalysisReadDto> CreateAsync(AnalysisCreateDto dto);
        Task<AnalysisReadDto> UpdateAsync(int id, AnalysisUpdateDto dto);
        Task<bool> DeleteAsync(int id);

        Task IncrementViewAsync(int id);
    }
}
