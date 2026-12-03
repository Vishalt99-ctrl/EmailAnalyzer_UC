
namespace MarkantEmailAnalyzer.API.DTOs.Email
{
    public class EmailAnalysisDto
    {
        public string? Language { get; set; }

        public string? EmailCategory { get; set; }

        public string? CustomerName { get; set; }

        public string? VendorName { get; set; }

        public string? OrderDate { get; set; }

        public string? DeliveryAddress { get; set; }

        public List<string> ProductNames { get; set; } = new();

        public List<string> GTINs { get; set; } = new();

        public string? Summary { get; set; }

        public double ConfidenceScore { get; set; }
    }
}
