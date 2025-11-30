
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.CategoryDTOs
{
    public class CategoryCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;
    }
}
