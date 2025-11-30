using StrategicStudiesPlatform.Application.DTOs.ReportDTOs;

namespace StrategicStudiesPlatform.Application.UseCaseInterface
{
    public interface IReportService
    {
        Task<IEnumerable<ReportReadDto>> GetAllAsync();
        Task<ReportReadDto?> GetByIdAsync(int id);
        Task<ReportReadDto> CreateAsync(ReportCreateDto dto);
        Task<ReportReadDto> UpdateAsync(int id, ReportUpdateDto dto);
        Task<bool> DeleteAsync(int id);

        Task IncrementViewAsync(int id);

    }
}
