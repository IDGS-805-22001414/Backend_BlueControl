using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedoresController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public ProveedoresController(BlueControlContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedores()
        {
            return await _context.Proveedores.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Proveedor>> PostProveedor(Proveedor proveedor)
        {
            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProveedores), new { id = proveedor.IdProveedor }, proveedor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedor(int id, Proveedor proveedor)
        {
            if (id != proveedor.IdProveedor) return BadRequest();
            _context.Entry(proveedor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProveedor(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null) return NotFound();

            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();
            return NoContent();
        }

      
        [HttpGet("compras")]
        public async Task<IActionResult> GetProveedoresConCompras()
        {
            var resultado = await _context.ComprasProveedores
                .Include(c => c.Proveedor)
                .GroupBy(c => c.Proveedor.Nombre)
                .Select(g => new
                {
                    Proveedor = g.Key,
                    TotalCompras = g.Sum(c => c.Total)
                })
                .OrderByDescending(x => x.TotalCompras)
                .ToListAsync();

            return Ok(resultado);
        }
    }
}
