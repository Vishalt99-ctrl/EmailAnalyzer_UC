
using Microsoft.AspNetCore.Mvc;
using MarkantEmailAnalyzer.API.BAL.Interfaces;
using MarkantEmailAnalyzer.API.DTOs.Email;

namespace MarkantEmailAnalyzer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmails()
        {
            var emails = await _emailService.GetEmailsAsync();

            return Ok(emails);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmailById(string id)
        {
            var email = await _emailService.GetEmailByIdAsync(id);

            if (email == null)
            {
                return NotFound("Email not found.");
            }

            return Ok(email);
        }
    }
}
