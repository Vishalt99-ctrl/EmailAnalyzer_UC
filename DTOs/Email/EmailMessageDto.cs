
namespace MarkantEmailAnalyzer.API.DTOs.Email
{
    public class EmailMessageDto
    {
        public string? Id { get; set; }

        public string? Subject { get; set; }

        public string? SenderName { get; set; }

        public string? SenderEmail { get; set; }

        public string? Body { get; set; }

        public DateTime? ReceivedDateTime { get; set; }

        public bool HasAttachments { get; set; }
    }
}
