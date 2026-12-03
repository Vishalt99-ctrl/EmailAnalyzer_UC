using MarkantEmailAnalyzer.API.DTOs.Email;

namespace MarkantEmailAnalyzer.API.BAL.Interfaces;

public interface IAttachmentExtractor
{
    Task<(bool Success, string Text, string? Error)> ExtractAsync(
        string fileName, string contentType, byte[] content, CancellationToken cancellationToken);
}

public interface IErpOrderRepository
{
    Task<IReadOnlyList<ErpOrderCandidate>> SearchAsync(
        ExtractedEmailFactsDto facts, CancellationToken cancellationToken);
}

public interface IOrderMatchingService
{
    EmailMatchingResultDto Match(
        string caseId,
        EmailCaseInputDto input,
        ExtractedEmailFactsDto facts,
        IReadOnlyList<ErpOrderCandidate> candidates);
}

public class ErpOrderCandidate
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderType { get; set; } = string.Empty;
    public string PartyName { get; set; } = string.Empty;
    public string? PartyEmail { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? OrderDate { get; set; }
    public string? ShipToAddress { get; set; }
    public string? PostalCode { get; set; }
    public string? City { get; set; }
    public string? ItemNumber { get; set; }
    public string? Gtin { get; set; }
    public string? ItemDescription { get; set; }
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }
}
