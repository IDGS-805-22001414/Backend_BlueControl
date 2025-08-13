using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlueControlAPI.Data;
using BlueControlAPI.Models;
using BlueControlAPI.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlueControlAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecetaProductoController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public RecetaProductoController(BlueControlContext context)
        {
            _context = context;
        }

        // GET: api/RecetaProducto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecetaProducto>>> GetRecetas()
        {
            return await _context.RecetasProductos
                .Include(r => r.Producto)
                .Include(r => r.MateriaPrima)
                .ToListAsync();
        }

        // GET: api/RecetaProducto/producto/5
        [HttpGet("producto/{idProducto}")]
        public async Task<ActionResult<IEnumerable<RecetaProducto>>> GetRecetasPorProducto(int idProducto)
        {
            return await _context.RecetasProductos
                .Where(r => r.IdProducto == idProducto)
                .Include(r => r.MateriaPrima)
                .ToListAsync();
        }

        // POST: api/RecetaProducto
        [HttpPost]
        public async Task<ActionResult<RecetaProducto>> PostReceta([FromBody] RecetaProductoDTO recetaDto)
        {
            try
            {
                var existeProducto = await _context.Productos.AnyAsync(p => p.IdProducto == recetaDto.IdProducto);
                if (!existeProducto)
                    return BadRequest("Producto no existe.");

                var materiaPrima = await _context.MateriasPrimas
                    .FirstOrDefaultAsync(m => m.IdMateriaPrima == recetaDto.IdMateriaPrima);
                if (materiaPrima == null)
                    return BadRequest("Materia Prima no existe.");

                var receta = new RecetaProducto
                {
                    IdProducto = recetaDto.IdProducto,
                    IdMateriaPrima = recetaDto.IdMateriaPrima,
                    Cantidad = recetaDto.Cantidad,
                    UnidadMedida = recetaDto.UnidadMedida,
                    NombreMateriaPrima = materiaPrima.Nombre  // ASIGNACIÓN CLAVE
                };

                _context.RecetasProductos.Add(receta);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetRecetas), new { id = receta.IdReceta }, receta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al guardar la receta", error = ex.Message });
            }
        }

        // PUT: api/RecetaProducto/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReceta(int id, [FromBody] RecetaProductoDTO recetaDto)
        {
            if (recetaDto.IdReceta == null || id != recetaDto.IdReceta)
                return BadRequest("El ID de la receta no coincide.");

            var receta = await _context.RecetasProductos.FindAsync(id);
            if (receta == null)
                return NotFound($"No se encontró la receta con ID {id}.");

            var existeProducto = await _context.Productos.AnyAsync(p => p.IdProducto == recetaDto.IdProducto);
            if (!existeProducto)
                return BadRequest("Producto no existe.");

            var materiaPrima = await _context.MateriasPrimas
                .FirstOrDefaultAsync(m => m.IdMateriaPrima == recetaDto.IdMateriaPrima);
            if (materiaPrima == null)
                return BadRequest("Materia Prima no existe.");

            // Actualizar campos, incluyendo nombre materia prima
            receta.IdProducto = recetaDto.IdProducto;
            receta.IdMateriaPrima = recetaDto.IdMateriaPrima;
            receta.Cantidad = recetaDto.Cantidad;
            receta.UnidadMedida = recetaDto.UnidadMedida;
            receta.NombreMateriaPrima = materiaPrima.Nombre;  // ASIGNACIÓN CLAVE

            _context.Entry(receta).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecetaExiste(id))
                    return NotFound($"No se encontró la receta con ID {id}.");
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/RecetaProducto/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReceta(int id)
        {
            var receta = await _context.RecetasProductos.FindAsync(id);
            if (receta == null)
                return NotFound($"No se encontró la receta con ID {id}.");

            _context.RecetasProductos.Remove(receta);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RecetaExiste(int id)
        {
            return _context.RecetasProductos.Any(e => e.IdReceta == id);
        }


        //  Preparar producto descontando materias primas (salida de inventario)
       
        [HttpPost("preparar/{idProducto}")]
        public async Task<IActionResult> PrepararProducto(int idProducto, [FromQuery] int cantidad = 1)
        {
            if (cantidad <= 0)
                return BadRequest("La cantidad debe ser mayor que cero.");

            var recetas = await _context.RecetasProductos
                .Where(r => r.IdProducto == idProducto)
                .ToListAsync();

            if (recetas == null || recetas.Count == 0)
                return BadRequest("El producto no tiene recetas definidas.");

            var producto = await _context.Productos.FindAsync(idProducto);
            if (producto == null)
                return NotFound("Producto no encontrado.");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal costoTotal = 0;

                foreach (var receta in recetas)
                {
                    var materia = await _context.MateriasPrimas.FindAsync(receta.IdMateriaPrima);
                    if (materia == null)
                        return BadRequest($"Materia prima con ID {receta.IdMateriaPrima} no existe.");

                    var cantidadNecesaria = receta.Cantidad * cantidad;
                    var cantidadNecesariaInt = (int)Math.Ceiling(cantidadNecesaria);

                    if (materia.Cantidad < cantidadNecesariaInt)
                        return BadRequest($"Stock insuficiente para materia prima: {materia.Nombre}");

                    // Restar del inventario
                    materia.Cantidad -= cantidadNecesariaInt;

                    // Acumular costo de esta materia prima
                    decimal costoMateria = cantidadNecesariaInt * materia.CostoUnitario.GetValueOrDefault();
                    costoTotal += costoMateria;

                    // Registrar movimiento
                    var movimiento = new MovimientoInventario
                    {
                        IdMateriaPrima = materia.IdMateriaPrima,
                        Fecha = DateTime.Now,
                        TipoMovimiento = "Salida",
                        Cantidad = cantidadNecesariaInt,
                        CostoUnitario = materia.CostoUnitario.GetValueOrDefault(),
                        CostoPromedio = materia.CostoUnitario.GetValueOrDefault(),
                        StockFinal = materia.Cantidad
                    };

                    _context.MovimientosInventario.Add(movimiento);
                }

                // Aumentar stock del producto final
                producto.Stock += cantidad;

                // Calcular nuevo costo promedio
                decimal nuevoCostoPromedio = Math.Round(costoTotal / cantidad, 2);
                producto.CostoPromedio = nuevoCostoPromedio;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Producto preparado correctamente.",
                    producto.IdProducto,
                    producto.Nombre,
                    producto.Stock,
                    producto.CostoPromedio
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Error al preparar producto", error = ex.Message });
            }
        }



    }
}
