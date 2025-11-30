namespace StrategicStudiesPlatform.Domain.Entities
{
    public class BaseEntity
    {

        public int Id { get; set; }
        public int ViewCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
}
