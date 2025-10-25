using EmailSendWebAPP.IInterface;
using System.Net;
using System.Net.Mail;

namespace EmailSendWebAPP.Utility
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var smtp = _config.GetSection("SmtpSettings");

            string host = smtp["Host"];
            int port = int.Parse(smtp["Port"]);
            bool enableSsl = bool.Parse(smtp["EnableSSL"]);
            string from = smtp["From"];
            string username = smtp["Username"];
            string password = smtp["Password"];

            try
            {
                using (var client = new SmtpClient(host, port))
                {
                    client.EnableSsl = enableSsl;
                    client.Credentials = new NetworkCredential(username, password);

                    var mail = new MailMessage
                    {
                        From = new MailAddress(from, "no-reply"),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    mail.To.Add(to);

                    await client.SendMailAsync(mail);
                    _logger.LogInformation("✅ Email successfully sent to {Recipient} with subject: {Subject}", to, subject);
                }
            }
            catch (SmtpException smtpEx)
            {
                _logger.LogError(smtpEx, "SMTP error while sending email to {Recipient}: {Message}", to, smtpEx.Message);
                throw; // rethrow for higher-level handling
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while sending email to {Recipient}: {Message}", to, ex.Message);
                throw;
            }

        }
    }
}
