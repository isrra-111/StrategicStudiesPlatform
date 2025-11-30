
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.AnalysisDTOs
{
    public class AnalysisCreateDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = null!;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int ContributorId { get; set; }

        [StringLength(2000)]
        public string? Summary { get; set; }

        [Required]
        public string Content { get; set; } = null!;

        [Required]
        public DateTime PublishedAt { get; set; }
    }
}
