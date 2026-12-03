using System.Text.Json;
using MarkantEmailAnalyzer.API.BAL.Interfaces;
using MarkantEmailAnalyzer.API.BAL.Services;
using MarkantEmailAnalyzer.API.Data;
using MarkantEmailAnalyzer.API.DTOs.Email;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarkantEmailAnalyzer.API.Controllers;

[ApiController]
[Route("api/pov")]
public class PovController : ControllerBase
{
    private readonly PovDbContext _db;
    private readonly IAttachmentExtractor _attachmentExtractor;
    private readonly IErpOrderRepository _erpRepository;
    private readonly IOrderMatchingService _matchingService;

    public PovController(
        PovDbContext db,
        IAttachmentExtractor attachmentExtractor,
        IErpOrderRepository erpRepository,
        IOrderMatchingService matchingService)
    {
        _db = db;
        _attachmentExtractor = attachmentExtractor;
        _erpRepository = erpRepository;
        _matchingService = matchingService;
    }

    [HttpPost("match")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<IActionResult> Match(
        [FromForm] string caseId,
        [FromForm] string? senderName,
        [FromForm] string? senderEmail,
        [FromForm] string subject,
        [FromForm] string body,
        [FromForm] DateTime? receivedDateTime,
        [FromForm] List<IFormFile>? attachments,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(caseId))
            return BadRequest("caseId is required.");

        var input = new EmailCaseInputDto
        {
            CaseId = caseId,
            SenderName = senderName,
            SenderEmail = senderEmail,
            Subject = subject ?? string.Empty,
            Body = body ?? string.Empty,
            ReceivedDateTime = receivedDateTime
        };

        var attachmentText = new System.Text.StringBuilder();
        var attachmentErrors = new List<string>();

        if (attachments != null)
        {
            foreach (var attachment in attachments)
            {
                await using var stream = attachment.OpenReadStream();
                using var memory = new MemoryStream();
                await stream.CopyToAsync(memory, cancellationToken);

                var extracted = await _attachmentExtractor.ExtractAsync(
                    attachment.FileName,
                    attachment.ContentType,
                    memory.ToArray(),
                    cancellationToken);

                if (extracted.Success)
                    attachmentText.AppendLine($"Attachment {attachment.FileName}:\n{extracted.Text}");
                else
                    attachmentErrors.Add($"{attachment.FileName}: {extracted.Error}");
            }
        }

        var extractor = new DeterministicEntityExtractor();
        var facts = extractor.Extract(input, attachmentText.ToString());
        var candidates = await _erpRepository.SearchAsync(facts, cancellationToken);
        var result = _matchingService.Match(caseId, input, facts, candidates);

        await _db.EmailCases.AddAsync(new EmailCaseEntity
        {
            CaseId = caseId,
            SenderName = senderName,
            SenderEmail = senderEmail,
            Subject = subject ?? string.Empty,
            Body = body ?? string.Empty,
            ReceivedDateTime = receivedDateTime,
            ExtractedFactsJson = JsonSerializer.Serialize(facts)
        }, cancellationToken);

        foreach (var candidate in result.Candidates)
        {
            await _db.Predictions.AddAsync(new PredictionEntity
            {
                CaseId = caseId,
                CandidateOrderNumber = candidate.OrderNumber,
                TotalScore = candidate.TotalScore,
                ConfidenceBand = candidate.ConfidenceBand,
                ResultJson = JsonSerializer.Serialize(candidate)
            }, cancellationToken);
        }

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            result,
            AttachmentErrors = attachmentErrors
        });
    }

    [HttpPost("feedback")]
    public async Task<IActionResult> Feedback([FromBody] HumanDecisionDto decision,
        CancellationToken cancellationToken)
    {
        var allowed = new[] { "Confirm", "Reject", "SelectDifferentOrder", "NoMatch" };
        if (!allowed.Contains(decision.Decision))
            return BadRequest("Decision must be Confirm, Reject, SelectDifferentOrder or NoMatch.");

        await _db.Feedback.AddAsync(new FeedbackEntity
        {
            CaseId = decision.CaseId,
            Decision = decision.Decision,
            SelectedOrderNumber = decision.SelectedOrderNumber,
            Reviewer = decision.Reviewer,
            CorrectionReason = decision.CorrectionReason
        }, cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new { Status = "Saved", decision.CaseId, decision.Decision });
    }

    [HttpGet("cases")]
    public async Task<IActionResult> Cases(CancellationToken cancellationToken)
    {
        var cases = await _db.EmailCases
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedUtc)
            .Take(100)
            .ToListAsync(cancellationToken);

        return Ok(cases);
    }
}
