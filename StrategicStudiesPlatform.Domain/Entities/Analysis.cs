
namespace StrategicStudiesPlatform.Domain.Entities
{
    public class Analysis:BaseEntity
    {
        public string Title { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int ContributorId { get; set; }
        public Contributor Contributor { get; set; } = null!;

        public string? Summary { get; set; }
        public string Content { get; set; } = null!;
        public DateTime PublishedAt { get; set; }
    }
}
