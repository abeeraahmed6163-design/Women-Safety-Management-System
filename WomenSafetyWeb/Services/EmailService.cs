
using MailKit.Net.Smtp;
using MimeKit;

namespace WomenSafetyWeb.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(_configuration["EmailSettings:Email"]) &&
            !string.IsNullOrWhiteSpace(_configuration["EmailSettings:AppPassword"]) &&
            !string.IsNullOrWhiteSpace(_configuration["EmailSettings:SmtpServer"]) &&
            _configuration.GetValue<int>("EmailSettings:Port") > 0;

        public async Task SendEmailAsync(
            string recipientEmail,
            string subject,
            string message)
        {
            var email = _configuration["EmailSettings:Email"];
            var password = _configuration["EmailSettings:AppPassword"]
                ?.Replace(" ", string.Empty, StringComparison.Ordinal);
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var port = _configuration.GetValue<int>("EmailSettings:Port");

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(smtpServer) ||
                port <= 0)
            {
                throw new InvalidOperationException(
                    "Email settings are missing."
                );
            }

            var emailMessage = new MimeMessage();

            emailMessage.From.Add(
                new MailboxAddress("SafeHer", email)
            );

            emailMessage.To.Add(
                MailboxAddress.Parse(recipientEmail)
            );

            emailMessage.Subject = subject;

            emailMessage.Body = new BodyBuilder
            {
                HtmlBody = message
            }.ToMessageBody();

            using var smtp = new SmtpClient
            {
                Timeout = 15000
            };
            var socketOptions = port == 465
                ? MailKit.Security.SecureSocketOptions.SslOnConnect
                : MailKit.Security.SecureSocketOptions.StartTls;

            await smtp.ConnectAsync(
                smtpServer,
                port,
                socketOptions
            );

            await smtp.AuthenticateAsync(email, password);

            await smtp.SendAsync(new SmtpSendRequest(emailMessage));

            await smtp.DisconnectAsync(true);
        }
    }
}
