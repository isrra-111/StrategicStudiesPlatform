
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.ContributorDTOs
{
    public class ContributorUpdateDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        [Url]
        [StringLength(1000)]
        public string? AvatarUrl { get; set; }

        [StringLength(500)]
        public string? Specialization { get; set; }
    }
}
