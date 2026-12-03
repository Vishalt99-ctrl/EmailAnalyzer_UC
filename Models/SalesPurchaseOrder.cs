namespace MarkantEmailAnalyzer.API.Models
{
    public class SalesPurchaseOrder
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string OrderType { get; set; } = string.Empty; // Sales or Purchase
        public int CustomerVendorId { get; set; }
        public string? Status { get; set; }
    }
}