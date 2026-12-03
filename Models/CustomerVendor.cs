namespace MarkantEmailAnalyzer.API.Models
{
    public class CustomerVendor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Customer or Vendor
        public string? Email { get; set; }
    }
}