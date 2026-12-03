using MarkantEmailAnalyzer.API.BAL.Interfaces;
using MarkantEmailAnalyzer.API.DTOs.Email;

namespace MarkantEmailAnalyzer.API.BAL.Services;

public class OrderMatchingService : IOrderMatchingService
{
    private static string Normalize(string? value) =>
        string.Join(" ", (value ?? string.Empty).Trim().ToLowerInvariant()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    public EmailMatchingResultDto Match(
        string caseId,
        EmailCaseInputDto input,
        ExtractedEmailFactsDto facts,
        IReadOnlyList<ErpOrderCandidate> candidates)
    {
        var ranked = candidates.Select(candidate =>
        {
            var scores = new Dictionary<string, double>
            {
                ["Party"] = PartyScore(facts, candidate),
                ["Item/Gtin"] = ItemScore(facts, candidate),
                ["Address"] = AddressScore(facts, candidate),
                ["Date"] = DateScore(facts, candidate),
                ["Quantity"] = QuantityScore(facts, candidate),
                ["Semantic"] = 0
            };

            var total = scores["Party"] * 0.25
                      + scores["Item/Gtin"] * 0.25
                      + scores["Address"] * 0.20
                      + scores["Date"] * 0.15
                      + scores["Quantity"] * 0.05
                      + scores["Semantic"] * 0.10;

            var contradictions = Contradictions(facts, candidate);
            if (contradictions.Count > 0)
                total = Math.Max(0, total - contradictions.Count * 10);

            var evidence = BuildEvidence(facts, candidate);
            var band = total switch
            {
                >= 85 when contradictions.Count == 0 => "High",
                >= 65 => "Medium",
                >= 45 => "Low",
                _ => "No reliable match"
            };

            return new CandidateOrderDto
            {
                OrderNumber = candidate.OrderNumber,
                OrderType = candidate.OrderType,
                TotalScore = Math.Round(total, 1),
                ConfidenceBand = band,
                SignalScores = scores,
                Evidence = evidence,
                Contradictions = contradictions
            };
        }).OrderByDescending(candidate => candidate.TotalScore).Take(3).ToList();

        var best = ranked.FirstOrDefault();
        var explanation = best == null
            ? "No candidate order could be evaluated safely."
            : $"Recommended from score {best.TotalScore}. Confidence band: {best.ConfidenceBand}.";

        return new EmailMatchingResultDto
        {
            CaseId = caseId,
            ExtractedFacts = facts,
            Candidates = ranked,
            ConfidenceBand = best?.ConfidenceBand ?? "No reliable match",
            Explanation = explanation
        };
    }

    private static double PartyScore(ExtractedEmailFactsDto facts, ErpOrderCandidate candidate)
    {
        if (!string.IsNullOrWhiteSpace(facts.SenderEmail) &&
            !string.IsNullOrWhiteSpace(candidate.PartyEmail) &&
            facts.SenderEmail.Equals(candidate.PartyEmail, StringComparison.OrdinalIgnoreCase)) return 100;

        if (!string.IsNullOrWhiteSpace(facts.PartyName) &&
            Normalize(facts.PartyName) == Normalize(candidate.PartyName)) return 90;

        if (!string.IsNullOrWhiteSpace(facts.PartyName) &&
            Normalize(candidate.PartyName).Contains(Normalize(facts.PartyName))) return 65;

        return 0;
    }

    private static double ItemScore(ExtractedEmailFactsDto facts, ErpOrderCandidate candidate)
    {
        if (facts.Gtins.Any(gtin => gtin.Equals(candidate.Gtin, StringComparison.OrdinalIgnoreCase))) return 100;
        if (facts.ItemNumbers.Any(item => item.Equals(candidate.ItemNumber, StringComparison.OrdinalIgnoreCase))) return 100;
        if (!string.IsNullOrWhiteSpace(facts.PartyName) &&
            !string.IsNullOrWhiteSpace(candidate.ItemDescription) &&
            Normalize(candidate.ItemDescription).Contains(Normalize(facts.PartyName))) return 35;
        return 0;
    }

    private static double AddressScore(ExtractedEmailFactsDto facts, ErpOrderCandidate candidate)
    {
        if (string.IsNullOrWhiteSpace(facts.DeliveryAddress) &&
            string.IsNullOrWhiteSpace(facts.PostalCode) && string.IsNullOrWhiteSpace(facts.City)) return 0;

        var matches = 0;
        if (!string.IsNullOrWhiteSpace(facts.PostalCode) &&
            facts.PostalCode.Equals(candidate.PostalCode, StringComparison.OrdinalIgnoreCase)) matches++;
        if (!string.IsNullOrWhiteSpace(facts.City) &&
            Normalize(facts.City) == Normalize(candidate.City)) matches++;
        if (!string.IsNullOrWhiteSpace(facts.DeliveryAddress) &&
            Normalize(facts.DeliveryAddress) == Normalize(candidate.ShipToAddress)) matches += 2;

        return matches switch { 3 or 2 => 100, 1 => 60, _ => 0 };
    }

    private static double DateScore(ExtractedEmailFactsDto facts, ErpOrderCandidate candidate)
    {
        if (!DateTime.TryParse(facts.OrderDate, out var requested) || candidate.OrderDate == null) return 0;
        var difference = Math.Abs((requested - candidate.OrderDate.Value).TotalDays);
        return difference switch { <= 3 => 100, <= 7 => 75, <= 14 => 50, _ => 0 };
    }

    private static double QuantityScore(ExtractedEmailFactsDto facts, ErpOrderCandidate candidate)
    {
        if (facts.Quantities.Count == 0) return 0;
        return facts.Quantities.Any(quantity =>
            decimal.TryParse(quantity, out var parsed) && parsed == candidate.Quantity) ? 100 : 0;
    }

    private static List<string> Contradictions(ExtractedEmailFactsDto facts, ErpOrderCandidate candidate)
    {
        var result = new List<string>();
        if (!string.IsNullOrWhiteSpace(facts.PostalCode) &&
            !string.IsNullOrWhiteSpace(candidate.PostalCode) &&
            !facts.PostalCode.Equals(candidate.PostalCode, StringComparison.OrdinalIgnoreCase))
            result.Add($"Postal code differs: email {facts.PostalCode}, ERP {candidate.PostalCode}");

        if (!string.IsNullOrWhiteSpace(facts.OrderDate) && DateTime.TryParse(facts.OrderDate, out var date) &&
            candidate.OrderDate != null && Math.Abs((date - candidate.OrderDate.Value).TotalDays) > 14)
            result.Add("Order date is outside the configured 14-day window.");

        return result;
    }

    private static List<EvidenceDto> BuildEvidence(ExtractedEmailFactsDto facts, ErpOrderCandidate candidate)
    {
        var evidence = new List<EvidenceDto>();
        if (!string.IsNullOrWhiteSpace(facts.SenderEmail)) evidence.Add(new EvidenceDto { Source = "Email Body", Field = "Sender", Value = facts.SenderEmail });
        if (facts.Gtins.Count > 0) evidence.Add(new EvidenceDto { Source = "Email Body/Attachment", Field = "GTIN", Value = string.Join(", ", facts.Gtins) });
        if (!string.IsNullOrWhiteSpace(candidate.ItemNumber)) evidence.Add(new EvidenceDto { Source = "ERP Order Line", Field = "Item Number", Value = candidate.ItemNumber });
        if (candidate.OrderDate != null) evidence.Add(new EvidenceDto { Source = "ERP Order Header", Field = "Order Date", Value = candidate.OrderDate.Value.ToString("yyyy-MM-dd") });
        return evidence;
    }
}
