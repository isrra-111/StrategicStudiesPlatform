
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.TranslationDTOs
{
    public class TranslationCreateDto
    {
        [Required]
        [StringLength(500)]
        public string OriginalTitle { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string TranslatedTitle { get; set; } = null!;

        [StringLength(100)]
        public string? SourceLanguage { get; set; }

        [Required]
        public string Content { get; set; } = null!;

        [StringLength(1000)]
        public string? OriginalSource { get; set; }

        [Required]
        public int ContributorId { get; set; }

        [Required]
        public int CategoryId { get; set; }

    }
}
