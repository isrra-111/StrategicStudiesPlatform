using Microsoft.AspNetCore.Mvc;
using StrategicStudiesPlatform.Application.DTOs.AnalysisDTOs;
using StrategicStudiesPlatform.Application.UseCaseImplementations;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalysisController : ControllerBase
    {
        private readonly IAnalysisService _analysisService;
        private readonly IAnalysisRepository _repo;

        public AnalysisController(IAnalysisService analysisService , IAnalysisRepository analysisRepository)
        {
            _analysisService = analysisService;
            _repo = analysisRepository;

        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _analysisService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _analysisService.GetByIdAsync(id);
            if (record == null)
                return NotFound();

            return Ok(record);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AnalysisCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _analysisService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AnalysisUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _analysisService.UpdateAsync(id, dto);
            return Ok(updated);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _analysisService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }


        [HttpPost("{id}/increment-view")]
        public async Task<IActionResult> IncrementView(int id)
        {
            var research = await _repo.GetByIdAsync(id);
            if (research == null)
                return NotFound();

            await _analysisService.IncrementViewAsync(id);
            return NoContent();
        }
    }
}
