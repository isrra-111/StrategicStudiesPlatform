
namespace StrategicStudiesPlatform.Domain.Entities
{
    public class Contributor:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string AvatarUrl { get; set; } = null;
        public string Specialization { get; set; } = null;

        // Navigation Properties
        public ICollection<Research> Researches { get; set; } = new HashSet<Research>();
        public ICollection<Report> Reports { get; set; } = new HashSet<Report>();
        public ICollection<Analysis> Analyses { get; set; } = new HashSet<Analysis>();
        public ICollection<Translation> Translations { get; set; } = new HashSet<Translation>();
        public ICollection<Summary> Summaries { get; set; } = new HashSet<Summary>();
    }
}
