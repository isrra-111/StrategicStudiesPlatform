
using StrategicStudiesPlatform.Application.DTOs.CategoryDTOs;
using StrategicStudiesPlatform.Application.DTOs.ContributorDTOs;

namespace StrategicStudiesPlatform.Application.DTOs.SummaryDTOs
{
    public class SummaryReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string SummaryText { get; set; } = null!;
        public string? OriginalSource { get; set; }
        public DateTime PublishedAt { get; set; }
        public ContributorReadDto Contributor { get; set; } = null!;
        public CategoryReadDto Category { get; set; } = null!;
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
