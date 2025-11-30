
namespace StrategicStudiesPlatform.Application.DTOs.ContactUsDTOs
{
    public class ContactUsReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Message { get; set; } = null!;
        public DateTime SentAt { get; set; }
    }
}
