
using AutoMapper;
using StrategicStudiesPlatform.Application.DTOs.ReportDTOs;
using StrategicStudiesPlatform.Application.DTOs.SummaryDTOs;
using StrategicStudiesPlatform.Application.DTOs.TranslationDTOs;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.Application.UseCaseImplementations
{
    public class TranslationService : ITranslationService
    {
        private readonly ITranslationRepository _repository;
        private readonly IMapper _mapper ;

        public TranslationService(ITranslationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;

        }

        public async Task<TranslationReadDto> CreateAsync(TranslationCreateDto dto)
        {
            var entity = _mapper.Map<Translation>(dto);
            await _repository.AddAsync(entity);

            var savedEntity = await _repository.GetByIdAsync(entity.Id);

            return _mapper.Map<TranslationReadDto>(savedEntity);

        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TranslationReadDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TranslationReadDto>>(data);
        }

        public async Task<TranslationReadDto> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<TranslationReadDto>(entity);
        }

        public async Task<TranslationReadDto> UpdateAsync(int id, TranslationUpdateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Translation with ID {id} not found.");

            }

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            return _mapper.Map<TranslationReadDto>(updated);
        }
    }
}
