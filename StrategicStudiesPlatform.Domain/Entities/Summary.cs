namespace StrategicStudiesPlatform.Domain.Entities
{
    public class Summary:BaseEntity
    {
        public string Title { get; set; } = null!;
        public string SummaryText { get; set; } = null!;
        public string? OriginalSource { get; set; }
        public DateTime PublishedAt { get; set; }

        public int ContributorId { get; set; }
        public Contributor Contributor { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

    }
}
