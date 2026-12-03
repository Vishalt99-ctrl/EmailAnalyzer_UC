
using MarkantEmailAnalyzer.API.DTOs.Email;

namespace MarkantEmailAnalyzer.API.BAL.Interfaces
{
    public interface IEmailService
    {
        Task<List<EmailMessageDto>> GetEmailsAsync();

        Task<EmailMessageDto?> GetEmailByIdAsync(string emailId);
    }
}
