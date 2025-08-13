using BlueControlAPI.Models;
using BlueControlAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudRegistroController : ControllerBase
    {
        private readonly SolicitudRegistroService _solicitudService;

        public SolicitudRegistroController(SolicitudRegistroService solicitudService)
        {
            _solicitudService = solicitudService;
        }

      
        [HttpGet("verificar")]
        public async Task<IActionResult> Verificar([FromQuery] string correo, [FromQuery] string usuario)
        {
            var existeCorreo = await _solicitudService.ExisteCorreo(correo);
            var existeUsuario = await _solicitudService.ExisteUsuario(usuario);

            return Ok(new
            {
                existeCorreo,
                existeUsuario
            });
        }

      
        [HttpPost("crear")]
        public async Task<IActionResult> CrearSolicitud([FromBody] SolicitudRegistro solicitud)
        {
            var creado = await _solicitudService.CrearSolicitud(solicitud);
            if (!creado)
                return BadRequest(new { mensaje = "El usuario ya existe o la solicitud no pudo crearse." });

            return Ok(new { mensaje = "Solicitud enviada correctamente" });
        }

     
        [Authorize(Roles = "Administrador")]
        [HttpGet("pendientes")]
        public async Task<IActionResult> ObtenerSolicitudesPendientes()
        {
            var solicitudes = await _solicitudService.ObtenerSolicitudesPendientes();
            return Ok(solicitudes);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost("aprobar/{id}")]
        public async Task<IActionResult> AprobarSolicitud(int id)
        {
            var resultado = await _solicitudService.AprobarSolicitud(id);
            if (!resultado)
                return NotFound(new { mensaje = "Solicitud no encontrada o usuario ya existe." });

            return Ok(new { mensaje = "Solicitud aprobada y usuario creado" });
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost("rechazar/{id}")]
        public async Task<IActionResult> RechazarSolicitud(int id)
        {
            var resultado = await _solicitudService.RechazarSolicitud(id);
            if (!resultado)
                return NotFound(new { mensaje = "Solicitud no encontrada." });

            return Ok(new { mensaje = "Solicitud rechazada" });
        }
    }
}
