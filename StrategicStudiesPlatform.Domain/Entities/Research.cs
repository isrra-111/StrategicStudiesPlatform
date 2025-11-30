namespace StrategicStudiesPlatform.Domain.Entities
{
    public class Research:BaseEntity
    {
        public string Title { get; set; } = null!;
        public int ContributorId { get; set; }
        public Contributor Contributor { get; set; } = null!;

        public string? Summary { get; set; }
        public string Content { get; set; } = null!;
        public string? Keywords { get; set; }
        public string? Source { get; set; }
        public string? FileUrl { get; set; }
        public DateTime PublishedAt { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

    }
}
