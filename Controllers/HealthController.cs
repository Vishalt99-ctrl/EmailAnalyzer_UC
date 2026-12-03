
using Microsoft.AspNetCore.Mvc;

namespace MarkantEmailAnalyzer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult CheckHealth()
        {
            return Ok(new
            {
                Status = "Healthy",
                Application = "Markant AI Email",
                Message = "Application is running successfully."
            });
        }
    }
}
