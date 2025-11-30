
using StrategicStudiesPlatform.Application.DTOs.CategoryDTOs;
using StrategicStudiesPlatform.Application.DTOs.ContributorDTOs;

namespace StrategicStudiesPlatform.Application.DTOs.AnalysisDTOs
{
    public class AnalysisReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public ContributorReadDto Contributor { get; set; } = null!;
        public CategoryReadDto Category { get; set; }
        public string? Summary { get; set; }
        public string Content { get; set; } = null!;
        public DateTime PublishedAt { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
