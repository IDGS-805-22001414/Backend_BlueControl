using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MateriaPrimaController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public MateriaPrimaController(BlueControlContext context)
        {
            _context = context;
        }

        // Obtener todas las materias primas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MateriaPrima>>> GetMateriaPrima()
        {
            return await _context.MateriasPrimas.ToListAsync();
        }

        //  Crear nueva materia prima
        [HttpPost]
        public async Task<ActionResult<MateriaPrima>> PostMateriaPrima(MateriaPrima materia)
        {
            _context.MateriasPrimas.Add(materia);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMateriaPrima), new { id = materia.IdMateriaPrima }, materia);
        }

        // Editar materia prima
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMateriaPrima(int id, MateriaPrima materia)
        {
            if (id != materia.IdMateriaPrima) return BadRequest();
            _context.Entry(materia).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //  Eliminar materia prima
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMateriaPrima(int id)
        {
            var materia = await _context.MateriasPrimas.FindAsync(id);
            if (materia == null) return NotFound();

            _context.MateriasPrimas.Remove(materia);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //  Obtener stock general de materias primas
        [HttpGet("stock")]
        public async Task<IActionResult> GetStockMateriaPrima()
        {
            var stock = await _context.MateriasPrimas
                .Select(m => new
                {
                    m.IdMateriaPrima,
                    m.Nombre,
                    m.Cantidad,
                    m.CostoUnitario
                })
                .ToListAsync();

            return Ok(stock);
        }

       
      
        // Obtener costo promedio actual de una materia prima específica
        
        [HttpGet("{id}/costo-promedio")]
        public async Task<IActionResult> GetCostoPromedio(int id)
        {
            var materia = await _context.MateriasPrimas.FindAsync(id);
            if (materia == null) return NotFound("Materia prima no encontrada.");

            return Ok(new
            {
                materia.IdMateriaPrima,
                materia.Nombre,
                CostoPromedio = materia.CostoUnitario
            });
        }

       
        // Obtener el Kardex (historial de movimientos) de una materia prima desde la tabla MovimientosInventario
       
        [HttpGet("{id}/kardex")]
        public async Task<IActionResult> GetKardex(int id)
        {
            var movimientos = await _context.MovimientosInventario
                .Where(m => m.IdMateriaPrima == id)
                .OrderBy(m => m.Fecha)
                .Select(m => new
                {
                    m.Fecha,
                    m.TipoMovimiento,
                    m.Cantidad,
                    m.CostoUnitario,
                    m.CostoPromedio,
                    m.StockFinal
                })
                .ToListAsync();

            var materia = await _context.MateriasPrimas.FindAsync(id);
            if (materia == null)
                return NotFound("Materia prima no encontrada.");

           
            return Ok(new
            {
                materia.IdMateriaPrima,
                materia.Nombre,
                CostoPromedioActual = materia.CostoUnitario,
                StockActual = materia.Cantidad,
                Movimientos = movimientos 
            });
        }

    }
}
