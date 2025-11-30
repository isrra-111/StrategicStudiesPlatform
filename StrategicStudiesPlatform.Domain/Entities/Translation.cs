namespace StrategicStudiesPlatform.Domain.Entities
{
    public class Translation:BaseEntity
    {
        public string OriginalTitle { get; set; } = null!;
        public string TranslatedTitle { get; set; } = null!;
        public string? SourceLanguage { get; set; }
        public string Content { get; set; } = null!;
        public string? OriginalSource { get; set; }

        public int ContributorId { get; set; }
        public Contributor Contributor { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

    }
}
