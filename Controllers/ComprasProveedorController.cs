using BlueControlAPI.Data;
using BlueControlAPI.Models;
using BlueControlWeb.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComprasProveedorController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public ComprasProveedorController(BlueControlContext context)
        {
            _context = context;
        }

        //Obtener todas las compras
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComprasProveedor>>> GetCompras()
        {
            return await _context.ComprasProveedores
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles)
                .ThenInclude(d => d.MateriaPrima)
                .ToListAsync();
        }

        //Registrer compra con DTO
        [HttpPost]
        public async Task<IActionResult> PostCompra([FromBody] CompraProveedorDTO compraDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var proveedor = await _context.Proveedores.FindAsync(compraDto.IdProveedor);
            if (proveedor == null)
                return BadRequest("El proveedor no existe.");

            var compra = new ComprasProveedor
            {
                IdProveedor = compraDto.IdProveedor,
                Fecha = DateTime.Now,
                Estado = "Registrada",
                MetodoPago = null,
                ComprobantePago = null,
                Detalles = compraDto.Detalles.Select(d => new DetalleCompraProveedor
                {
                    IdMateriaPrima = d.IdMateriaPrima,
                    Cantidad = d.Cantidad,
                    CantidadRecibida = 0,
                    CostoUnitario = d.CostoUnitario
                }).ToList()
            };

            compra.Total = compra.Detalles.Sum(d => Convert.ToDecimal(d.Cantidad) * Convert.ToDecimal(d.CostoUnitario));

            _context.ComprasProveedores.Add(compra);
            await _context.SaveChangesAsync();

            return Ok(compra);
        }

        //  Obtener compra por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompraById(int id)
        {
            var compra = await _context.ComprasProveedores
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles)
                .ThenInclude(d => d.MateriaPrima)
                .FirstOrDefaultAsync(c => c.IdCompraProveedor == id);

            if (compra == null)
                return NotFound();

            return Ok(compra);
        }

        // Eliminar compra
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompra(int id)
        {
            var compra = await _context.ComprasProveedores
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.IdCompraProveedor == id);

            if (compra == null)
                return NotFound();

            // Revertir stock si compra completada
            if (compra.Estado == "Completada")
            {
                foreach (var detalle in compra.Detalles)
                {
                    var materia = await _context.MateriasPrimas.FindAsync(detalle.IdMateriaPrima);
                    if (materia != null)
                    {
                        materia.Cantidad = Convert.ToInt32(detalle.CantidadRecibida);
                    }
                }
            }

            _context.ComprasProveedores.Remove(compra);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //  Pagar compra
        [HttpPut("{id}/pagar")]
        public async Task<IActionResult> PagarCompra(int id, [FromBody] PagoCompraDTO pagoDto)
        {
            var compra = await _context.ComprasProveedores.FindAsync(id);
            if (compra == null) return NotFound();

            if (compra.Estado != "Registrada")
                return BadRequest("La compra debe estar en estado 'Registrada' para pagar.");

            compra.Estado = "Pagada";
            compra.MetodoPago = pagoDto.MetodoPago;
            compra.ComprobantePago = pagoDto.ComprobantePago;

            await _context.SaveChangesAsync();

            return Ok(compra);
        }

        // Recibir compra (COSTEO PROMEDIO + REGISTRO KARDEX)
        [HttpPut("{id}/recibir")]
        public async Task<IActionResult> RecibirCompra(int id, [FromBody] RecepcionCompraDTO recepcionDto)
        {
            var compra = await _context.ComprasProveedores
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.IdCompraProveedor == id);

            if (compra == null) return NotFound();

            if (compra.Estado != "Pagada")
                return BadRequest("La compra debe estar en estado 'Pagada' para confirmar recepción.");

            foreach (var detRec in recepcionDto.Detalles)
            {
                var detalle = compra.Detalles.FirstOrDefault(d => d.IdDetalleCompra == detRec.IdDetalleCompra);
                if (detalle == null)
                    return BadRequest($"Detalle con Id {detRec.IdDetalleCompra} no existe.");

                if (detRec.CantidadRecibida > detalle.Cantidad)
                    return BadRequest("Cantidad recibida no puede ser mayor a la cantidad comprada.");

                detalle.CantidadRecibida = Convert.ToInt32(detRec.CantidadRecibida);

                var materia = await _context.MateriasPrimas.FindAsync(detalle.IdMateriaPrima);
                if (materia != null)
                {
                    var cantidadAnterior = Convert.ToInt32(materia.Cantidad);
                    var costoAnterior = Convert.ToDecimal(materia.CostoUnitario);
                    var valorAnterior = cantidadAnterior * costoAnterior;

                    var cantidadNueva = Convert.ToInt32(detRec.CantidadRecibida);
                    var costoNuevo = Convert.ToDecimal(detalle.CostoUnitario);
                    var valorNuevo = cantidadNueva * costoNuevo;

                    var nuevaCantidadTotal = cantidadAnterior + cantidadNueva;

                    if (nuevaCantidadTotal > 0)
                    {
                        materia.CostoUnitario = (valorAnterior + valorNuevo) / nuevaCantidadTotal;
                    }

                    materia.Cantidad = nuevaCantidadTotal;

                    var movimiento = new MovimientoInventario
                    {
                        IdMateriaPrima = materia.IdMateriaPrima,
                        Fecha = DateTime.Now,
                        TipoMovimiento = "Entrada",
                        Cantidad = cantidadNueva,
                        CostoUnitario = costoNuevo,
                        CostoPromedio = (decimal)materia.CostoUnitario,
                        StockFinal = (int)materia.Cantidad
                    };

                    _context.MovimientosInventario.Add(movimiento);
                }
            }

            compra.Estado = "Completada";

            await _context.SaveChangesAsync();

            return Ok(compra);
        }

        // Reporte: total compras por proveedor
        [HttpGet("reporte/proveedores")]
        public async Task<IActionResult> GetComprasPorProveedor()
        {
            var reporte = await _context.ComprasProveedores
                .Include(c => c.Proveedor)
                .GroupBy(c => c.Proveedor.Nombre)
                .Select(g => new
                {
                    proveedor = g.Key,
                    totalCompras = g.Sum(c => Convert.ToDecimal(c.Total)),
                    numeroCompras = g.Count()
                })
                .OrderByDescending(r => r.totalCompras)
                .ToListAsync();

            return Ok(reporte);
        }

        // Reporte: compras por rango de fechas
        [HttpGet("reporte/fechas")]
        public async Task<IActionResult> GetComprasPorFechas([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
        {
            var compras = await _context.ComprasProveedores
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles)
                .ThenInclude(d => d.MateriaPrima)
                .Where(c => c.Fecha >= fechaInicio && c.Fecha <= fechaFin)
                .OrderBy(c => c.Fecha)
                .ToListAsync();

            return Ok(compras);
        }

        // Reporte: desglose por materia prima
        [HttpGet("reporte/materias-primas")]
        public async Task<IActionResult> GetComprasPorMateriaPrima()
        {
            var reporte = await _context.DetallesComprasProveedores
                .Include(d => d.MateriaPrima)
                .GroupBy(d => d.MateriaPrima.Nombre)
                .Select(g => new
                {
                    materiaPrima = g.Key,
                    cantidadComprada = g.Sum(x => Convert.ToInt32(x.Cantidad)),
                    totalGastado = g.Sum(x => Convert.ToDecimal(x.Cantidad) * Convert.ToDecimal(x.CostoUnitario))
                })
                .OrderByDescending(r => r.totalGastado)
                .ToListAsync();

            return Ok(reporte);
        }
    }
}
