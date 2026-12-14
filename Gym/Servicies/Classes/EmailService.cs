using Gym.EmailHelper;
using Gym.Servicies.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Gym.Servicies.Classes
{
    public class EmailService : IEmailService
    {

        private readonly Mailsetting _options;
        public EmailService(IOptions<Mailsetting> options)
        {
            _options = options.Value;
        }
        public async Task SendEmailAsync(Email email)
        {
            
            //Mail
            var mail = new MimeMessage()
            {
                Subject = email.Subject
            };
            mail.From.Add(new MailboxAddress(_options.DisplayName,_options.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body=new TextPart("html") { Text=email.Body };
            //mailserver=>google
            // protocol smtp
            using var smtp = new SmtpClient();
          await  smtp.ConnectAsync(_options.Host, _options.Port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_options.Email, _options.Password);
            //sendemail
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
