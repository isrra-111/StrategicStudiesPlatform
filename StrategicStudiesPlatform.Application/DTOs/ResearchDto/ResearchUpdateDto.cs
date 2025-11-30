using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.ResearchDto
{
    public class ResearchUpdateDto
    {

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = null!;

        public int ContributorId { get; set; }

        [StringLength(2000)]
        public string? Summary { get; set; }

        [Required]
        public string Content { get; set; } = null!;

        [StringLength(500)]
        public string? Keywords { get; set; }

        [StringLength(1000)]
        public string? Source { get; set; }

        [Url]
        [StringLength(1000)]
        public IFormFile? File { get; set; }
        public string? FileUrl { get; set; }


        public DateTime PublishedAt { get; set; }

        public int CategoryId { get; set; }
    }

}
