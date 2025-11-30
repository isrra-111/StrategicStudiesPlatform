using Microsoft.AspNetCore.Mvc;
using StrategicStudiesPlatform.Application.UseCaseInterface;

namespace StrategicStudiesPlatform.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("الاستعلام فارغ.");

            var results = await _searchService.SearchAsync(query);
            if (!results.Any())
                return NotFound("لا توجد نتائج مطابقة.");

            return Ok(results);
        }
    }
}
