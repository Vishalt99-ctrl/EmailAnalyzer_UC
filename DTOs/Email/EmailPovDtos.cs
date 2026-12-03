namespace MarkantEmailAnalyzer.API.DTOs.Email;

public class ExtractedEmailFactsDto
{
    public string? SenderName { get; set; }
    public string? SenderEmail { get; set; }
    public string? PartyName { get; set; }
    public string? OrderNumber { get; set; }
    public string? OrderDate { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? PostalCode { get; set; }
    public string? City { get; set; }
    public List<string> ItemNumbers { get; set; } = [];
    public List<string> Gtins { get; set; } = [];
    public List<string> Quantities { get; set; } = [];
}

public class EmailCaseInputDto
{
    public string CaseId { get; set; } = string.Empty;
    public string? SenderName { get; set; }
    public string? SenderEmail { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime? ReceivedDateTime { get; set; }
}

public class EvidenceDto
{
    public string Source { get; set; } = string.Empty;
    public string Field { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class CandidateOrderDto
{
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderType { get; set; } = string.Empty;
    public double TotalScore { get; set; }
    public string ConfidenceBand { get; set; } = string.Empty;
    public Dictionary<string, double> SignalScores { get; set; } = new();
    public List<EvidenceDto> Evidence { get; set; } = [];
    public List<string> Contradictions { get; set; } = [];
}

public class EmailMatchingResultDto
{
    public string CaseId { get; set; } = string.Empty;
    public ExtractedEmailFactsDto ExtractedFacts { get; set; } = new();
    public List<CandidateOrderDto> Candidates { get; set; } = [];
    public string ConfidenceBand { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
}

public class HumanDecisionDto
{
    public string CaseId { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty;
    public string? SelectedOrderNumber { get; set; }
    public string? Reviewer { get; set; }
    public string? CorrectionReason { get; set; }
}
