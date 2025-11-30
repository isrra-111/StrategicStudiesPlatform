
using StrategicStudiesPlatform.Application.DTOs.CategoryDTOs;
using StrategicStudiesPlatform.Application.DTOs.ContributorDTOs;

namespace StrategicStudiesPlatform.Application.DTOs.TranslationDTOs
{
    public class TranslationReadDto
    {
        public int Id { get; set; }
        public string OriginalTitle { get; set; } = null!;
        public string TranslatedTitle { get; set; } = null!;
        public string? SourceLanguage { get; set; }
        public string Content { get; set; } = null!;
        public string? OriginalSource { get; set; }
        public ContributorReadDto Contributor { get; set; } = null!;
        public CategoryReadDto Category { get; set; } = null!;
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
