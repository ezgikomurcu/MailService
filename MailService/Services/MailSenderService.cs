using MailService.Models;
using MailService.Models;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace MailService.Services
{
    public class MailSenderService
    {
        private readonly SmtpSettings _smtpSettings;

        public MailSenderService(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value;
        }

        public async Task SendEmailAsync(MailRequest request)
        {
            using (var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port))
            {
                client.EnableSsl = _smtpSettings.EnableSsl;
                client.Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password);

                var MailMessage = new MailMessage
                {
                    From = new MailAddress(request.Sender),
                    Subject = request.Subject,
                    Body = request.Content,
                    IsBodyHtml = true
                };

                MailMessage.To.Add(request.Receiver);

                await client.SendMailAsync(MailMessage);
            }
        }
    }
}