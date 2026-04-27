using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
 
namespace GreenCarWash.Common.Email
{
    public class EmailService
    {
        private readonly EmailSettings _settings;
 
        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }
 
        public async Task Send(string to, string subject, string body,bool isHtml = true)
        {
            var smtp = new SmtpClient(_settings.SmtpHost)
            {
                Port = _settings.Port,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_settings.User, _settings.Password),
                EnableSsl = _settings.EnableSsl,

                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout=10000
            };
 
            
            
            var mail = new MailMessage
            {
                From = new MailAddress(_settings.From, "Green Car Wash"),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml  
            };
             mail.To.Add(to);

            await smtp.SendMailAsync(mail);
        }
    }
}
 