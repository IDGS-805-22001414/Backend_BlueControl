using Microsoft.EntityFrameworkCore;
using BlueControlAPI.Data;
using BlueControlAPI.Models;
using BlueControlWeb.DTOs;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class CotizacionesController : ControllerBase
{
    private readonly BlueControlContext _context;

    private readonly decimal costoInstalacionFijo = 200m;
    private readonly decimal costoEnvioFijo = 0m; 

    public CotizacionesController(BlueControlContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CrearCotizacion([FromBody] CotizacionDTO dto)
    {
        if (dto.Cantidad < 1)
            return BadRequest("La cantidad debe ser al menos 1");

        var producto = await _context.Productos.FindAsync(dto.IdProducto);
        if (producto == null)
            return NotFound("Producto no encontrado");

        decimal precioUnitario = producto.CostoPromedio + (producto.CostoPromedio * 0.50m);

        decimal costoInstalacion = dto.IncluyeInstalacion ? costoInstalacionFijo : 0;
        decimal costoEnvio = costoEnvioFijo;

        decimal total = (precioUnitario * dto.Cantidad) + costoInstalacion + costoEnvio;

        var cotizacion = new Cotizacion
        {
            NombreUsuario = dto.NombreUsuario,
            IdProducto = dto.IdProducto,
            Cantidad = dto.Cantidad,
            IncluyeInstalacion = dto.IncluyeInstalacion,
            DireccionEnvio = dto.DireccionEnvio,
            PrecioUnitario = precioUnitario,
            CostoInstalacion = costoInstalacion,
            CostoEnvio = costoEnvio,
            Total = total,
            FechaCreacion = DateTime.Now
        };

        _context.Cotizaciones.Add(cotizacion);
        await _context.SaveChangesAsync();

        return Ok(cotizacion);
    }

    [HttpGet("usuario/{nombreUsuario}")]
    public async Task<IActionResult> ObtenerCotizacionesUsuario(string nombreUsuario)
    {
        var cotizaciones = await _context.Cotizaciones
            .Include(c => c.Producto) 
            .Where(c => c.NombreUsuario == nombreUsuario)
            .OrderByDescending(c => c.FechaCreacion)
            .ToListAsync();

        return Ok(cotizaciones);
    }
}

