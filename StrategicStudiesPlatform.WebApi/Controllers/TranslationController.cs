using Microsoft.AspNetCore.Mvc;
using StrategicStudiesPlatform.Application.DTOs.AnalysisDTOs;
using StrategicStudiesPlatform.Application.DTOs.TranslationDTOs;
using StrategicStudiesPlatform.Application.UseCaseImplementations;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TranslationController : ControllerBase
    {
        private readonly ITranslationService _translationService;
        private readonly ITranslationRepository _repo;

        public TranslationController(ITranslationService translationService, ITranslationRepository repo)
        {
            _translationService = translationService;
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _translationService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _translationService.GetByIdAsync(id);
            if (record == null)
                return NotFound();

            return Ok(record);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TranslationCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _translationService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TranslationUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await  _translationService.UpdateAsync(id, dto);
            return Ok(updated);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _translationService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

    }
}
