using BlueControlAPI.DTOs;
using BlueControlAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            var usuario = await _authService.LoginAsync(loginDto);
            if (usuario == null)
                return Unauthorized(new { mensaje = "Credenciales inválidas" });

        
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.Usuario),   
                new Claim(ClaimTypes.Role, usuario.Rol),       
                new Claim("idUsuario", usuario.IdUsuario.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                Usuario = usuario.Usuario,
                Rol = usuario.Rol,
                Token = tokenString
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistroDTO registroDto)
        {
            var registrado = await _authService.RegistrarUsuario(registroDto);
            if (!registrado)
                return BadRequest(new { mensaje = "No se pudo registrar el usuario" });

            return Ok(new { mensaje = "Usuario registrado correctamente" });
        }
    }
}
