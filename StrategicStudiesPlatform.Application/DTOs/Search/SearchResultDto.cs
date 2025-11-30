
namespace StrategicStudiesPlatform.Application.DTOs.Search
{
    public class SearchResultDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string? Summary { get; set; }
        public string ContributorName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string? FileUrl { get; set; }
        public DateTime PublishedAt { get; set; }
        public int ViewCount { get; set; }
    }
}
