
using AutoMapper;
using StrategicStudiesPlatform.Application.DTOs.ReportDTOs;
using StrategicStudiesPlatform.Application.DTOs.ResearchDto;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.Application.UseCaseImplementations
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _repository;
        private readonly IMapper _mapper;

        public ReportService(IReportRepository repository, IMapper mapper)
        {
            _repository = repository;   
            _mapper = mapper;
            
        }
        public async Task<ReportReadDto> CreateAsync(ReportCreateDto dto)
        {

            var entity = _mapper.Map<Report>(dto);
            await _repository.AddAsync(entity);

            var savedEntity = await _repository.GetByIdAsync(entity.Id);

            return _mapper.Map<ReportReadDto>(savedEntity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ReportReadDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ReportReadDto>>(data);
        }

        public async Task<ReportReadDto> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ReportReadDto>(entity);
        }

        public async Task<ReportReadDto> UpdateAsync(int id, ReportUpdateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Report with ID {id} not found.");

            }

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            return _mapper.Map<ReportReadDto>(updated);
        }
        public async Task IncrementViewAsync(int id)
        {
            await _repository.IncrementViewCountAsync(id);
        }
    }
}
