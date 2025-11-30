using Microsoft.AspNetCore.Mvc;
using StrategicStudiesPlatform.Application.DTOs.ResearchDto;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.Interfaces;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResearchController : ControllerBase
    {
        private readonly IResearchService _researchService;
        private readonly IResearchRepository _repo;
        private readonly IFileService _fileService;

        public ResearchController(IResearchService researchService, IResearchRepository researchRepository,
         IFileService fileService)
        {
            _researchService = researchService;
            _repo = researchRepository;
            _fileService = fileService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _researchService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _researchService.GetByIdAsync(id);
            if (record == null)
                return NotFound();

            return Ok(record);

        }

        // Create with optional file
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] ResearchCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.File != null)
            {
                dto.FileUrl = await _fileService.UploadFileAsync(dto.File, "research");
            }

            var created = await _researchService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // Update with optional file
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] ResearchUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();
            if (dto.File != null)
            {
                // Delete the old file if it exists
                if (!string.IsNullOrEmpty(existing.FileUrl))
                    _fileService.DeleteFile(existing.FileUrl);

                dto.FileUrl = await _fileService.UploadFileAsync(dto.File, "research");
            }
            else
            {
                // stay with the existing file url
                dto.FileUrl = existing.FileUrl;
            }

            var updated = await _researchService.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            if (!string.IsNullOrEmpty(existing.FileUrl))
                _fileService.DeleteFile(existing.FileUrl);

            await _researchService.DeleteAsync(id);

            return NoContent();
        }
            [HttpPost("{id}/increment-view")]
            public async Task<IActionResult> IncrementView(int id)
            {
                var research = await _repo.GetByIdAsync(id);
                if (research == null)
                    return NotFound();

                await _researchService.IncrementViewAsync(id);
                return NoContent();
            }

       

    }

}
