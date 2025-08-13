using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public VentasController(BlueControlContext context)
        {
            _context = context;
        }

        // Obtener todas las ventas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venta>>> GetVentas()
        {
            return await _context.Ventas.ToListAsync();
        }

        // Crear una nueva venta
        [HttpPost]
        public async Task<ActionResult<Venta>> PostVenta(Venta venta)
        {
            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVentas), new { id = venta.IdVenta }, venta);
        }

        // Eliminar una venta
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVenta(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null) return NotFound();

            _context.Ventas.Remove(venta);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Obtener estadísticas de ventas mensuales
        [HttpGet("estadisticas-mensuales")]
        public async Task<IActionResult> GetVentasMensuales()
        {
            var ventas = await _context.Ventas
                .GroupBy(v => new { v.FechaVenta.Year, v.FechaVenta.Month })
                .Select(g => new
                {
                    Anio = g.Key.Year,
                    Mes = g.Key.Month,
                    Total = g.Sum(v => v.Total) 
                })
                .OrderBy(e => e.Anio)
                .ThenBy(e => e.Mes)
                .ToListAsync();

            return Ok(ventas);
        }
    }
}
