using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BlueControlAPI.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task EnviarCorreoAsync(string para, string asunto, string cuerpo)
        {
            var fromEmail = _config["Email:FromEmail"];
            var fromPassword = _config["Email:Password"];

            var fromAddress = new MailAddress(fromEmail, "BlueControl");
            var toAddress = new MailAddress(para);

            using (var smtp = new SmtpClient
            {
                Host = _config["Email:SmtpHost"],
                Port = int.Parse(_config["Email:SmtpPort"]!),
                EnableSsl = true,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            })
            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = asunto,
                Body = cuerpo
            })
            {
                await smtp.SendMailAsync(message);
            }
        }
    }
}
