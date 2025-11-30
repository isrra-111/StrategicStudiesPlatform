
using AutoMapper;
using StrategicStudiesPlatform.Application.DTOs.AnalysisDTOs;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.Application.UseCaseImplementations
{
    public class AnalysisService : IAnalysisService
    {
        private readonly IAnalysisRepository _repository;
        private readonly IMapper _mapper;

        public AnalysisService(IAnalysisRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;

        }
        public async Task<AnalysisReadDto> CreateAsync(AnalysisCreateDto dto)
        {
            var entity = _mapper.Map<Analysis>(dto);
            await _repository.AddAsync(entity);

            var savedEntity = await _repository.GetByIdAsync(entity.Id);

            return _mapper.Map<AnalysisReadDto>(savedEntity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<AnalysisReadDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<AnalysisReadDto>>(data);
        }

        public async Task<AnalysisReadDto> GetByIdAsync(int id)
        {

            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<AnalysisReadDto>(entity);
        }

        public async Task<AnalysisReadDto> UpdateAsync(int id, AnalysisUpdateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Analysis with ID {id} not found.");

            }

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            return _mapper.Map<AnalysisReadDto>(updated);
        }
        public async Task IncrementViewAsync(int id)
        {
            await _repository.IncrementViewCountAsync(id);
        }
    }
}
