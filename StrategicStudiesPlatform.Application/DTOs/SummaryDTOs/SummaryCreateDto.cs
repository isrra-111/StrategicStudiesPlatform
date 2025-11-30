
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.SummaryDTOs
{
    public class SummaryCreateDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = null!;

        [Required]
        public string SummaryText { get; set; } = null!;

        [StringLength(1000)]
        public string? OriginalSource { get; set; }

        [Required]
        public DateTime PublishedAt { get; set; }

        [Required]
        public int ContributorId { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
