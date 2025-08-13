using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueControlAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComprasClienteController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public ComprasClienteController(BlueControlContext context)
        {
            _context = context;
        }

  
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComprasCliente>>> GetCompras()
        {
            return await _context.ComprasClientes
                .Include(c => c.Usuario)
                .Include(c => c.Producto)
                .ToListAsync();
        }

       
        [HttpGet("usuario/{nombreUsuario}")]
        public async Task<ActionResult<IEnumerable<ComprasCliente>>> GetComprasPorNombreUsuario(string nombreUsuario)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
            if (usuario == null)
                return NotFound("Usuario no encontrado");

            var compras = await _context.ComprasClientes
                .Where(c => c.IdUsuario == usuario.IdUsuario)
                .Include(c => c.Producto)
                .ToListAsync();

            if (compras == null || !compras.Any())
                return NotFound("No se encontraron compras para este usuario");

            return compras;
        }

        
        [HttpGet("usuario/pagadas/{nombreUsuario}")]
        public async Task<ActionResult<IEnumerable<ComprasCliente>>> GetComprasPagadasPorUsuario(string nombreUsuario)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
            if (usuario == null)
                return NotFound("Usuario no encontrado");

            var comprasPagadas = await _context.ComprasClientes
                .Where(c => c.IdUsuario == usuario.IdUsuario && c.Pagado == true)
                .Include(c => c.Producto)
                .ToListAsync();

            if (comprasPagadas == null || !comprasPagadas.Any())
                return NotFound("No se encontraron compras pagadas para este usuario");

            return comprasPagadas;
        }

     
        [HttpPost]
        public async Task<ActionResult<ComprasCliente>> RealizarCompra([FromBody] CompraDTO compraDto)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == compraDto.NombreUsuario);
            if (usuario == null)
                return NotFound("Usuario no encontrado");

            var producto = await _context.Productos.FindAsync(compraDto.IdProducto);
            if (producto == null)
                return NotFound("Producto no encontrado");

            if (producto.Stock < compraDto.Cantidad)
                return BadRequest("No hay stock suficiente");

            producto.Stock -= compraDto.Cantidad;

            var compra = new ComprasCliente
            {
                IdUsuario = usuario.IdUsuario,
                IdProducto = compraDto.IdProducto,
                Cantidad = compraDto.Cantidad,
                PrecioPagado = producto.CostoPromedio * compraDto.Cantidad,
                Pagado = false,
                DireccionEnvio = compraDto.DireccionEnvio
            };

            _context.ComprasClientes.Add(compra);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCompras), new { id = compra.IdCompra }, compra);
        }

    
        [HttpPut("pagar/{id}")]
        public async Task<IActionResult> PagarCompra(int id, [FromBody] PagoDTO datosPago)
        {
            var compra = await _context.ComprasClientes.FindAsync(id);
            if (compra == null)
                return NotFound();

            compra.Pagado = true;
            compra.MetodoPago = datosPago.MetodoPago;
            compra.DireccionEnvio = datosPago.DireccionEnvio;

            string baseUrl = "https://localhost:7240";

            compra.UrlManualUsuario = "https://drive.google.com/file/d/1kOVeHfd8HRfCwjn_Zl_h1SJ528RnwQ7E/view?usp=drive_link";
            compra.UrlGarantia = "https://drive.google.com/file/d/16SYSHkn0liUAC7cCsX_znX0dv6qA-DpA/view?usp=drive_link";
            compra.UrlQRApp = "https://i.pinimg.com/736x/27/99/f3/2799f3ffb4c4c8dd1d374e12e2486b77.jpg";

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Compra pagada con éxito" });
        }

    
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompra(int id)
        {
            var compra = await _context.ComprasClientes.FindAsync(id);
            if (compra == null)
                return NotFound();

            _context.ComprasClientes.Remove(compra);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpGet("ventas/totales")]
        public async Task<ActionResult<object>> ObtenerTotalesVentas()
        {
            var totalVentas = await _context.ComprasClientes
                .Where(c => c.Pagado)
                .SumAsync(c => c.PrecioPagado);

            var totalCompras = await _context.ComprasClientes
                .CountAsync(c => c.Pagado);

            return Ok(new
            {
                TotalVentas = totalVentas,
                TotalCompras = totalCompras
            });
        }

       
        [HttpGet("ventas/porusuario")]
        public async Task<ActionResult<IEnumerable<object>>> ObtenerVentasPorUsuario()
        {
            var ventasPorUsuario = await _context.ComprasClientes
                .Where(c => c.Pagado)
                .GroupBy(c => c.IdUsuario)
                .Select(g => new
                {
                    IdUsuario = g.Key,
                    CantidadCompras = g.Count(),
                    TotalGastado = g.Sum(c => c.PrecioPagado),
                    Usuario = _context.Usuarios.FirstOrDefault(u => u.IdUsuario == g.Key)
                })
                .ToListAsync();

            return Ok(ventasPorUsuario);
        }
    }

  
    public class CompraDTO
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public string? DireccionEnvio { get; set; }
    }

 
    public class PagoDTO
    {
        public string MetodoPago { get; set; } = string.Empty;
        public string DireccionEnvio { get; set; } = string.Empty;
    }
}
