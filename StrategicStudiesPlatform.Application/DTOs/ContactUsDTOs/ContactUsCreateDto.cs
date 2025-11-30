
using System.ComponentModel.DataAnnotations;

namespace StrategicStudiesPlatform.Application.DTOs.ContactUsDTOs
{
    public class ContactUsCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(320)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(300)]
        public string Subject { get; set; } = null!;

        [Required]
        [StringLength(5000)]
        public string Message { get; set; } = null!;
    }
}
