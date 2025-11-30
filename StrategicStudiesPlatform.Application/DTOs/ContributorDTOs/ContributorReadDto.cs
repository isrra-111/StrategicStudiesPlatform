
namespace StrategicStudiesPlatform.Application.DTOs.ContributorDTOs
{
    public class ContributorReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public string? Specialization { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
