using Microsoft.AspNetCore.Mvc;
using StrategicStudiesPlatform.Application.DTOs.ReportDTOs;
using StrategicStudiesPlatform.Application.DTOs.ResearchDto;
using StrategicStudiesPlatform.Application.UseCaseImplementations;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.Interfaces;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly IReportRepository _repo;
        private readonly IFileService _fileService;

        public ReportController(IReportService reportService, IReportRepository repo , IFileService fileService)
        {
            _reportService = reportService;
            _repo = repo;
            _fileService = fileService;
            
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _reportService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _reportService.GetByIdAsync(id);
            if (record == null)
                return NotFound();

            return Ok(record);

        }

        // Create with optional file
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] ReportCreateDto dto )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.File != null)
            {
                dto.FileUrl = await _fileService.UploadFileAsync(dto.File, "report");
            }

            var created = await _reportService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // Update with optional file
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] ReportUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            if (dto.File != null)
            {
                if (!string.IsNullOrEmpty(existing.FileUrl))
                    _fileService.DeleteFile(existing.FileUrl);

                dto.FileUrl = await _fileService.UploadFileAsync(dto.File, "report");
            }
            else
            {
                dto.FileUrl = existing.FileUrl;
            }

            var updated = await _reportService.UpdateAsync(id, dto);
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

            await _reportService.DeleteAsync(id);

            return NoContent();
        }

        [HttpPost("{id}/increment-view")]
        public async Task<IActionResult> IncrementView(int id)
        {
            var research = await _repo.GetByIdAsync(id);
            if (research == null)
                return NotFound();

            await _reportService.IncrementViewAsync(id);
            return NoContent();
        }
    }
}
