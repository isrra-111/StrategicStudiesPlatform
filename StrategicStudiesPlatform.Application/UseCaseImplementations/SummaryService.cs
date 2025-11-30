
using AutoMapper;
using StrategicStudiesPlatform.Application.DTOs.ReportDTOs;
using StrategicStudiesPlatform.Application.DTOs.SummaryDTOs;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.Application.UseCaseImplementations
{
    public class SummaryService : ISummaryService
    {
        private readonly ISummaryRepository _repository;
        private readonly IMapper _mapper;

        public SummaryService(ISummaryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
            
        }
        public async Task<SummaryReadDto> CreateAsync(SummaryCreateDto dto)
        {
            var entity = _mapper.Map<Summary>(dto);
            await _repository.AddAsync(entity);

            var savedEntity = await _repository.GetByIdAsync(entity.Id);

            return _mapper.Map<SummaryReadDto>(savedEntity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<SummaryReadDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SummaryReadDto>>(data);
        }

        public async Task<SummaryReadDto> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<SummaryReadDto>(entity);
        }

        public async Task<SummaryReadDto> UpdateAsync(int id, SummaryUpdateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Summary with ID {id} not found.");

            }

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            return _mapper.Map<SummaryReadDto>(updated);
        }
    }
}
