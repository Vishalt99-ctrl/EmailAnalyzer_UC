
namespace MarkantEmailAnalyzer.API.DTOs.Email
{
    public class EmailAttachmentDto
    {
        public string? Id { get; set; }

        public string? FileName { get; set; }

        public string? ContentType { get; set; }

        public long? Size { get; set; }

        public bool IsInline { get; set; }
    }
}
