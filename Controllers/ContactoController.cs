using BlueControlAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactoController : ControllerBase
    {
        [HttpPost]
        public IActionResult EnviarCorreo([FromBody] ContactoDTO contacto)
        {
            try
            {
                var fromAddress = new MailAddress("alondramartinezgore@gmail.com", "BlueControl Contacto");
                var toAddress = new MailAddress("alondramartinezgore@gmail.com", "BlueControl Admin");

                const string fromPassword = "qcac kddb glae fsup";
              

                string subject = $"📬 Nuevo mensaje de contacto: {contacto.Asunto}";
                string body = $@"
🔹 Nombre: {contacto.Nombre}
🔹 Correo: {contacto.Correo}

💬 Mensaje:
{contacto.Mensaje}
";

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }

                return Ok(new { mensaje = "¡Correo enviado exitosamente!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al enviar el correo", detalle = ex.Message });
            }
        }
    }
}
