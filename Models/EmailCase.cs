namespace MarkantEmailAnalyzer.API.Models
{
    public class EmailCase
    {
        public int Id { get; set; }
        public string Sender { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string? Body { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? Status { get; set; }
        public string? GraphMessageId { get; set; }
    }
}