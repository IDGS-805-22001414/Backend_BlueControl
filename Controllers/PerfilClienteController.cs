using BlueControlAPI.Data;
using BlueControlAPI.Models;
using BlueControlAPI.Models.Dtos;  // Importa los DTOs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Cliente")]
    public class PerfilClienteController : ControllerBase
    {
        private readonly BlueControlContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PerfilClienteController(BlueControlContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // ✅ Obtener datos del perfil
        [HttpGet("mi-perfil")]
        public async Task<ActionResult<object>> GetMiPerfil()
        {
            var nombreUsuario = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            return Ok(new
            {
                usuario.NombreUsuario,
                usuario.Correo
            });
        }

        //  Actualizar nombre de usuario (máx 2 cambios)
        [HttpPut("cambiar-nombre")]
        public async Task<IActionResult> CambiarNombre([FromBody] CambiarNombreDto dto)
        {
            var nombreUsuario = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);

            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            if (usuario.CambiosNombre >= 2)
                return BadRequest("Ya alcanzaste el límite de cambios de nombre.");

            var nuevoNombre = dto?.NuevoNombre;

            // Validación: mínimo 4 caracteres, solo letras, números y "_"
            if (string.IsNullOrWhiteSpace(nuevoNombre) || nuevoNombre.Length < 4 ||
                !Regex.IsMatch(nuevoNombre, @"^[a-zA-Z0-9_]+$"))
            {
                return BadRequest("El nombre de usuario debe tener al menos 4 caracteres y solo contener letras, números o _.");
            }

            usuario.NombreUsuario = nuevoNombre;
            usuario.CambiosNombre++;

            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok("Nombre de usuario actualizado correctamente.");
        }

        //  Actualizar contraseña (máx 2 cambios)
        [HttpPut("cambiar-password")]
        public async Task<IActionResult> CambiarPassword([FromBody] CambiarPasswordDto dto)
        {
            var nombreUsuario = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);

            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            if (usuario.CambiosContrasena >= 2)
                return BadRequest("Ya alcanzaste el límite de cambios de contraseña.");

            var nuevaPass = dto?.NuevaPassword;

            // Validación contraseña segura
            if (string.IsNullOrWhiteSpace(nuevaPass) ||
                !Regex.IsMatch(nuevaPass, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$"))
            {
                return BadRequest("La contraseña debe tener mínimo 8 caracteres, incluyendo mayúscula, minúscula, número y símbolo.");
            }

            usuario.Contrasena = nuevaPass;
            usuario.CambiosContrasena++;

            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok("Contraseña actualizada correctamente.");
        }
    }
}
