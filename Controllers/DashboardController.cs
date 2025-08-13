using BlueControlAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public DashboardController(BlueControlContext context)
        {
            _context = context;
        }

        [HttpGet("resumen")]
        public async Task<IActionResult> ObtenerResumen()
        {
            var totalUsuarios = await _context.Usuarios.CountAsync();
            var totalProductos = await _context.Productos.CountAsync();
            var totalVentas = await _context.ComprasClientes.CountAsync();
            var totalProveedores = await _context.Proveedores.CountAsync();
            var totalComentarios = await _context.Comentarios.CountAsync();

            return Ok(new
            {
                totalUsuarios,
                totalProductos,
                totalVentas,
                totalProveedores,
                totalComentarios
            });
        }
    }
}
