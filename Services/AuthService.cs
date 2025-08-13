using BlueControlAPI.Data;
using BlueControlAPI.DTOs;
using BlueControlAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlueControlAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly BlueControlContext _context;
        private readonly IConfiguration _config;

        public AuthService(BlueControlContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<UsuarioDTO?> LoginAsync(LoginDTO loginDto)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == loginDto.Usuario);

            if (usuario == null || usuario.Contrasena != loginDto.Contrasena)
                return null;

            if (!usuario.IsActive)
                return null;

            var token = GenerarToken(usuario);

            return new UsuarioDTO
            {
                Usuario = usuario.NombreUsuario,
                Rol = usuario.Rol,
                Token = token
            };
        }

        public async Task<UsuarioDTO?> ValidarUsuario(LoginDTO login)
        {
            return await LoginAsync(login);
        }

        public async Task<bool> RegistrarUsuario(RegistroDTO registro)
        {
            var existe = await _context.Usuarios.AnyAsync(u => u.NombreUsuario == registro.NombreUsuario);
            if (existe)
                return false;

            var nuevo = new Usuario
            {
                NombreUsuario = registro.NombreUsuario,
                Contrasena = registro.Contrasena,
                Rol = registro.Rol,
                
                IsActive = registro.Rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase)
            };

            _context.Usuarios.Add(nuevo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CambiarEstadoUsuario(int idUsuario, bool nuevoEstado)
        {
            var usuario = await _context.Usuarios.FindAsync(idUsuario);
            if (usuario == null)
                return false;

            usuario.IsActive = nuevoEstado;
            await _context.SaveChangesAsync();
            return true;
        }

        private string GenerarToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
