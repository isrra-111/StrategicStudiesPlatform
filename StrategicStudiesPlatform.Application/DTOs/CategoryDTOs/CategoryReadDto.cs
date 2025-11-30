
namespace StrategicStudiesPlatform.Application.DTOs.CategoryDTOs
{
    public class CategoryReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
