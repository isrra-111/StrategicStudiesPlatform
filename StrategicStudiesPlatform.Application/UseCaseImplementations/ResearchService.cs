

using AutoMapper;
using StrategicStudiesPlatform.Application.DTOs.ResearchDto;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.Entities;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.Application.UseCaseImplementations
{
    public class ResearchService : IResearchService
    {
        private readonly IResearchRepository _repository;
        private readonly IMapper _mapper;

        public ResearchService(IResearchRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
            
        }
        public async Task<ResearchReadDto> CreateAsync(ResearchCreateDto dto)
        {
            var entity = _mapper.Map<Research>(dto);
            await _repository.AddAsync(entity);

            var savedEntity = await _repository.GetByIdAsync(entity.Id);

            return _mapper.Map<ResearchReadDto>(savedEntity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ResearchReadDto>> GetAllAsync()
        {
           var data= await _repository.GetAllAsync();
              return _mapper.Map<IEnumerable<ResearchReadDto>>(data);
        }

        public async Task<ResearchReadDto> GetByIdAsync(int id)
        {
             var entity= await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ResearchReadDto>(entity);
        }

        public async Task<ResearchReadDto> UpdateAsync(int id, ResearchUpdateDto dto)
        {
            var existing= await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Research with ID {id} not found.");

            }

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            return _mapper.Map<ResearchReadDto>(updated);
        }

        public async Task IncrementViewAsync(int id)
        {
            await _repository.IncrementViewCountAsync(id);
        }

       
    }
}
