using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly BlueControlContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuariosController(BlueControlContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Obtener todos los usuarios
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        // Obtener administradores
        [HttpGet("admins")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetAdmins()
        {
            return await _context.Usuarios
                .Where(u => u.Rol == "Administrador")
                .ToListAsync();
        }

        // Obtener clientes
        [HttpGet("clientes")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetClientes()
        {
            return await _context.Usuarios
                .Where(u => u.Rol == "Cliente")
                .ToListAsync();
        }

        // Crear usuario
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
        {
            var usuarioActual = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;

            // Solo el admin prioritario puede crear administradores
            if (usuario.Rol == "Administrador" && usuarioActual != "alondramartinezgore@gmail.com")
            {
                return Forbid("Solo el administrador prioritario puede crear otros administradores.");
            }

            //  Validar que el correo sea obligatorio y tenga formato válido
            if (string.IsNullOrWhiteSpace(usuario.Correo) || !new EmailAddressAttribute().IsValid(usuario.Correo))
            {
                return BadRequest("Debe proporcionar un correo válido para el usuario.");
            }

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsuarios), new { id = usuario.IdUsuario }, usuario);
        }

        // Obtener usuario por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound();

            return usuario;
        }

        // Editar usuario
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutUsuario(int id, Usuario usuario)
        {
            if (id == 1)
                return BadRequest("No se puede modificar al administrador principal.");

            if (id != usuario.IdUsuario)
                return BadRequest();

            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Eliminar usuario
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            if (id == 1)
                return BadRequest("No se puede eliminar al administrador principal.");

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound();

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
