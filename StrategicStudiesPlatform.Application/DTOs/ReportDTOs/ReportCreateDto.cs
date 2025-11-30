using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.ReportDTOs
{
    public class ReportCreateDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = null!;

        [Required]
        public int ContributorId { get; set; }

        [StringLength(2000)]
        public string? Summary { get; set; }

        [Required]
        public string Content { get; set; } = null!;

        public IFormFile? File { get; set; }

        [Url]
        [StringLength(1000)]
        public string? FileUrl { get; set; }


        [Required]
        public DateTime PublishedAt { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
