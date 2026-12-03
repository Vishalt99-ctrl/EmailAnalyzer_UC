
using MarkantEmailAnalyzer.API.BAL.Interfaces;
using MarkantEmailAnalyzer.API.DAL;
using MarkantEmailAnalyzer.API.DTOs.Email;
using MarkantEmailAnalyzer.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MarkantEmailAnalyzer.API.BAL.Services
{
    public class EmailService : IEmailService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IGraphService _graphService;
        private readonly IGraphAuthService _graphAuthService;

        public EmailService(
            IGraphService graphService,
            IGraphAuthService graphAuthService,
            ApplicationDbContext dbContext)
        {
            _graphService = graphService;
            _graphAuthService = graphAuthService;
            _dbContext = dbContext;
        }

        public async Task<List<EmailMessageDto>> GetEmailsAsync()
        {
            // Step 1: Access Token generate karo
            var accessToken =
                await _graphAuthService.GetAccessTokenAsync();

            // Step 2: Microsoft Graph se emails fetch karo
            var json =
                await _graphService.GetInboxEmailsAsync(accessToken);

            // Step 3: JSON ko read karo
            using var document = JsonDocument.Parse(json);

            var emails = new List<EmailMessageDto>();

            if (!document.RootElement.TryGetProperty(
                "value", out var emailArray))
            {
                return emails;
            }

            foreach (var item in emailArray.EnumerateArray())
            {
                var email = new EmailMessageDto
                {
                    Id = GetString(item, "id"),
                    Subject = GetString(item, "subject"),
                    Body = GetEmailBody(item),
                    ReceivedDateTime = GetDate(item),
                    HasAttachments = GetBool(item, "hasAttachments")
                };

                if (item.TryGetProperty("from", out var from) &&
                    from.TryGetProperty("emailAddress", out var address))
                {
                    email.SenderName = GetString(address, "name");
                    email.SenderEmail = GetString(address, "address");
                }

                var exists = await _dbContext.EmailCases
    .AnyAsync(x => x.GraphMessageId == email.Id);

                if (!exists)
                {
                    _dbContext.EmailCases.Add(new EmailCase
                    {
                        GraphMessageId = email.Id,
                        Sender = email.SenderEmail ?? email.SenderName ?? "Unknown",
                        Subject = email.Subject ?? "(No Subject)",
                        Body = email.Body,
                        ReceivedDate = email.ReceivedDateTime ?? DateTime.UtcNow,
                        Status = "New"
                    });
                }

                emails.Add(email);
            }
            await _dbContext.SaveChangesAsync();

            return emails;
        }

        public async Task<EmailMessageDto?> GetEmailByIdAsync(
            string emailId)
        {
            var emails = await GetEmailsAsync();

            return emails.FirstOrDefault(
                email => email.Id == emailId);
        }

        private static string? GetString(
            JsonElement element, string property)
        {
            return element.TryGetProperty(property, out var value)
                ? value.GetString()
                : null;
        }

        private static string? GetEmailBody(JsonElement item)
        {
            return item.TryGetProperty("body", out var body)
                ? GetString(body, "content")
                : null;
        }

        private static DateTime? GetDate(JsonElement item)
        {
            var value = GetString(item, "receivedDateTime");

            return DateTime.TryParse(value, out var date)
                ? date
                : null;
        }

        private static bool GetBool(
            JsonElement element, string property)
        {
            return element.TryGetProperty(property, out var value)
                && value.ValueKind == JsonValueKind.True;
        }
    }
}


//Ye code kya karega?
//1. Access Token generate karega.
//2. Microsoft Graph API ko call karega.
//3. Inbox se emails ka JSON response lega.
//4. JSON ko EmailMessageDto mein convert karega.
//5. Emails ki list return karega.