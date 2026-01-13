using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace ResignationAPI.Services.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(IOptions<EmailSettings> settings, ILogger<SmtpEmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct)
        {
            // If SMTP is not configured, we log and skip to keep the API runnable out-of-the-box.
            if (string.IsNullOrWhiteSpace(_settings.Smtp.Host) || string.IsNullOrWhiteSpace(_settings.FromEmail))
            {
                _logger.LogWarning("SMTP is not configured. Email to {ToEmail} with subject '{Subject}' was not sent.", toEmail, subject);
                return;
            }

            using var message = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(new MailAddress(toEmail));

            using var client = new SmtpClient(_settings.Smtp.Host, _settings.Smtp.Port)
            {
                EnableSsl = _settings.Smtp.EnableSsl
            };

            if (!string.IsNullOrWhiteSpace(_settings.Smtp.Username))
            {
                client.Credentials = new NetworkCredential(_settings.Smtp.Username, _settings.Smtp.Password);
            }

            // SmtpClient does not support CancellationToken directly; we honor cancellation before/after send.
            ct.ThrowIfCancellationRequested();
            await client.SendMailAsync(message);
            ct.ThrowIfCancellationRequested();
        }
    }
}
