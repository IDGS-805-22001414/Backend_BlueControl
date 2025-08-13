using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace BlueControlAPI.Services
{
    public class SolicitudRegistroService
    {
        private readonly BlueControlContext _context;
        private readonly IConfiguration _config;

        public SolicitudRegistroService(BlueControlContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        //  Verifica si el correo ya existe en usuarios o en solicitudes pendientes
        public async Task<bool> ExisteCorreo(string correo)
        {
            return await _context.Usuarios.AnyAsync(u => u.Correo == correo) ||
                   await _context.SolicitudesRegistro.AnyAsync(s => s.Correo == correo);
        }

        // Verifica si el usuario ya existe en usuarios o en solicitudes pendientes
        public async Task<bool> ExisteUsuario(string usuario)
        {
            return await _context.Usuarios.AnyAsync(u => u.NombreUsuario == usuario) ||
                   await _context.SolicitudesRegistro.AnyAsync(s => s.Usuario == usuario);
        }

        public async Task<bool> CrearSolicitud(SolicitudRegistro solicitud)
        {
          
            var usuarioExistente = await ExisteUsuario(solicitud.Usuario);
            var correoExistente = await ExisteCorreo(solicitud.Correo);

            if (usuarioExistente || correoExistente)
                return false;

            _context.SolicitudesRegistro.Add(solicitud);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SolicitudRegistro>> ObtenerSolicitudesPendientes()
        {
            return await _context.SolicitudesRegistro
                .Where(s => s.Estado == "Pendiente")
                .ToListAsync();
        }

        public async Task<bool> AprobarSolicitud(int id)
        {
            var solicitud = await _context.SolicitudesRegistro.FindAsync(id);
            if (solicitud == null) return false;

            
            if (await ExisteUsuario(solicitud.Usuario) || await ExisteCorreo(solicitud.Correo))
                return false;

            solicitud.Estado = "Aprobada";

            
            var contrasenaTemporal = GenerarContrasenaTemporal();
            var nuevoUsuario = new Usuario
            {
                NombreUsuario = solicitud.Usuario,
                Contrasena = contrasenaTemporal,
                Rol = "Cliente",
                Correo = solicitud.Correo,
                IsActive = true
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            
            await EnviarCorreoBienvenida(solicitud.Correo, nuevoUsuario.NombreUsuario, contrasenaTemporal);

            return true;
        }

        public async Task<bool> RechazarSolicitud(int id)
        {
            var solicitud = await _context.SolicitudesRegistro.FindAsync(id);
            if (solicitud == null) return false;

            solicitud.Estado = "Rechazada";
            await _context.SaveChangesAsync();

            
            await EnviarCorreoRechazo(solicitud.Correo, solicitud.Usuario);

            return true;
        }

        private string GenerarContrasenaTemporal()
        {
            return "Temp" + Guid.NewGuid().ToString("N").Substring(0, 6); 
        }

        private async Task EnviarCorreoBienvenida(string correoDestino, string usuario, string contrasena)
        {
            var fromEmail = _config["Email:FromEmail"];
            var fromPassword = _config["Email:Password"];

            var fromAddress = new MailAddress(fromEmail, "BlueControl");
            var toAddress = new MailAddress(correoDestino);

            string subject = "✅ Aprobación de tu cuenta en BlueControl";
            string body = $"Hola {usuario},\n\nTu cuenta ha sido aprobada.\n\n" +
                          $"Usuario: {usuario}\nContraseña temporal: {contrasena}\n\n" +
                          "Por seguridad, cámbiala al iniciar sesión.\n\n¡Bienvenido a BlueControl!";

            await EnviarCorreo(fromAddress, fromPassword, toAddress, subject, body);
        }

        private async Task EnviarCorreoRechazo(string correoDestino, string usuario)
        {
            var fromEmail = _config["Email:FromEmail"];
            var fromPassword = _config["Email:Password"];

            var fromAddress = new MailAddress(fromEmail, "BlueControl");
            var toAddress = new MailAddress(correoDestino);

            string subject = "❌ Tu solicitud en BlueControl ha sido rechazada";
            string body = $"Hola {usuario},\n\nLamentamos informarte que tu solicitud de registro fue rechazada.\n" +
                          "Si crees que esto es un error, contacta con el administrador.\n\nBlueControl.";

            await EnviarCorreo(fromAddress, fromPassword, toAddress, subject, body);
        }

        private async Task EnviarCorreo(MailAddress fromAddress, string fromPassword, MailAddress toAddress, string subject, string body)
        {
            using var smtp = new SmtpClient
            {
                Host = _config["Email:SmtpHost"],
                Port = int.Parse(_config["Email:SmtpPort"]!),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            };

            await smtp.SendMailAsync(message);
        }
    }
}
