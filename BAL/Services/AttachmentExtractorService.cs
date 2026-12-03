using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using MarkantEmailAnalyzer.API.BAL.Interfaces;
using UglyToad.PdfPig;

namespace MarkantEmailAnalyzer.API.BAL.Services;

public class AttachmentExtractorService : IAttachmentExtractor
{
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    };

    public Task<(bool Success, string Text, string? Error)> ExtractAsync(
        string fileName,
        string contentType,
        byte[] content,
        CancellationToken cancellationToken)
    {
        if (content.Length == 0)
            return Task.FromResult((false, string.Empty, "Attachment is empty."));

        if (content.Length > 10 * 1024 * 1024)
            return Task.FromResult((false, string.Empty, "Attachment exceeds the 10 MB POV limit."));

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var supported = AllowedTypes.Contains(contentType) ||
                        extension is ".pdf" or ".docx" or ".xlsx";

        if (!supported)
            return Task.FromResult((false, string.Empty, "Unsupported attachment type. Supported types: PDF, DOCX and XLSX."));

        try
        {
            var text = extension switch
            {
                ".pdf" => ExtractPdf(content),
                ".docx" => ExtractDocx(content),
                ".xlsx" => ExtractExcel(content),
                _ => string.Empty
            };

            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult((true, text, string.IsNullOrWhiteSpace(text)
                ? "No selectable text was found in the attachment."
                : null));
        }
        catch (Exception exception)
        {
            return Task.FromResult((false, string.Empty, $"Attachment could not be parsed: {exception.Message}"));
        }
    }

    private static string ExtractPdf(byte[] content)
    {
        using var stream = new MemoryStream(content);
        using var document = PdfDocument.Open(stream);

        return string.Join("\n", document.GetPages().SelectMany(page =>
            page.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries)));
    }

    private static string ExtractDocx(byte[] content)
    {
        using var stream = new MemoryStream(content);
        using var document = WordprocessingDocument.Open(stream, false);

        return document.MainDocumentPart?.Document.Body?.Descendants<Text>()
            .Select(text => text.Text)
            .Aggregate(new System.Text.StringBuilder(), (builder, text) => builder.AppendLine(text))
            .ToString() ?? string.Empty;
    }

    private static string ExtractExcel(byte[] content)
    {
        using var stream = new MemoryStream(content);
        using var workbook = new XLWorkbook(stream);
        var output = new System.Text.StringBuilder();

        foreach (var sheet in workbook.Worksheets)
        {
            output.AppendLine($"Sheet: {sheet.Name}");
            foreach (var row in sheet.RowsUsed())
                output.AppendLine(string.Join(" | ", row.CellsUsed().Select(cell => cell.GetString())));
        }

        return output.ToString();
    }
}
