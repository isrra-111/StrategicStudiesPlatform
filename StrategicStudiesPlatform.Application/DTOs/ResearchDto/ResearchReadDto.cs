using StrategicStudiesPlatform.Application.DTOs.CategoryDTOs;
using StrategicStudiesPlatform.Application.DTOs.ContributorDTOs;

namespace StrategicStudiesPlatform.Application.DTOs.ResearchDto
{
    public class ResearchReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public ContributorReadDto Contributor { get; set; } = null!;
        public string? Summary { get; set; }
        public string Content { get; set; } = null!;
        public string? Keywords { get; set; }
        public string? Source { get; set; }
        public string? FileUrl { get; set; }
        public DateTime PublishedAt { get; set; }
        public CategoryReadDto Category { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
