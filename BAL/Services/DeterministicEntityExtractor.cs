using MarkantEmailAnalyzer.API.DTOs.Email;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MarkantEmailAnalyzer.API.BAL.Services;

public class DeterministicEntityExtractor
{
    public ExtractedEmailFactsDto Extract(EmailCaseInputDto input, string attachmentText)
    {
        var text = $"{input.Subject}\n{input.Body}\n{attachmentText}";

        var email = input.SenderEmail;
        var emailMatch = Regex.Match(text, @"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}", RegexOptions.IgnoreCase);
        if (string.IsNullOrWhiteSpace(email) && emailMatch.Success)
            email = emailMatch.Value;

        var gtins = Regex.Matches(text, @"(?<!\d)\d{8}(?:\d{5}|\d{6})?(?!\d)")
            .Select(match => match.Value)
            .Where(value => value.Length is 8 or 13 or 14)
            .Distinct().Take(20).ToList();

        var itemNumbers = Regex.Matches(text, @"(?i)(?:item|artikel|product|sku)[^A-Z0-9]{0,10}([A-Z0-9][A-Z0-9-]{2,29})")
            .Select(match => match.Groups[1].Value)
            .Distinct(StringComparer.OrdinalIgnoreCase).Take(20).ToList();

        var quantities = Regex.Matches(text, @"(?i)(?:qty|quantity|menge|quantity)[^0-9]{0,10}(\d+(?:[.,]\d+)?)")
            .Select(match => match.Groups[1].Value.Replace(',', '.'))
            .Distinct().Take(20).ToList();

        var postalCode = Regex.Match(text, @"\b(?:[A-Z]-)?\d{4,5}(?:\s[A-Z]{1,2})?\b",
            RegexOptions.IgnoreCase).Value;

        var date = Regex.Matches(text, @"\b\d{4}-\d{2}-\d{2}\b|\b\d{1,2}[./-]\d{1,2}[./-]\d{2,4}\b")
            .Select(match => ParseDate(match.Value))
            .FirstOrDefault(value => value != null);

        return new ExtractedEmailFactsDto
        {
            SenderName = input.SenderName,
            SenderEmail = email,
            PartyName = input.SenderName,
            OrderNumber = Regex.Match(text, @"(?i)(?:sales order|purchase order|order|auftrag|bestellung)[^A-Z0-9]{0,10}([A-Z0-9-]{3,20})")
                .Groups[1].Value,
            OrderDate = date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            PostalCode = postalCode,
            Gtins = gtins,
            ItemNumbers = itemNumbers,
            Quantities = quantities
        };
    }

    private static DateTime? ParseDate(string value)
    {
        var formats = new[] { "yyyy-MM-dd", "dd.MM.yyyy", "MM/dd/yyyy", "d/M/yyyy", "dd-MM-yyyy" };
        return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces, out var date) ? date : null;
    }
}
