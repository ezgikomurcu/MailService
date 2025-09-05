using MailService.Models;
using MailService.Services;
using Microsoft.AspNetCore.Mvc;

namespace MailService.Controllers
{
    [ApiController]
    [Route("api/mail")]
    public class MailController : ControllerBase
    {
        private readonly MailSenderService _MailService;

        public MailController(MailSenderService MailService)
        {
            _MailService = MailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] MailRequest request)
        {
            try
            {
                await _MailService.SendEmailAsync(request);
                return Ok("Email başarıyla gönderildi.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Hata: {ex.Message}");
            }
        }
    }
}