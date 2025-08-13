using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueControlAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController : ControllerBase
    {
        private readonly BlueControlContext _context;

        public ComentariosController(BlueControlContext context)
        {
            _context = context;
        }

        //  Obtener todos los comentarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetComentarios()
        {
            return await _context.Comentarios.ToListAsync();
        }

        //  Crear nuevo comentario
        [HttpPost]
        public async Task<ActionResult<Comentario>> PostComentario(Comentario comentario)
        {
            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetComentarios), new { id = comentario.IdComentario }, comentario);
        }

        //  Eliminar comentario
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComentario(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null)
                return NotFound();

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        
        [HttpGet("estadisticas")]
        public async Task<IActionResult> GetEstadisticasComentarios()
        {
            var estadisticas = await _context.Comentarios
                .GroupBy(c => c.Puntaje)
                .Select(g => new
                {
                    Puntaje = g.Key,
                    Total = g.Count()
                })
                .OrderByDescending(e => e.Puntaje)
                .ToListAsync();

            return Ok(estadisticas);
        }

       
        [HttpPut("responder/{id}")]
        public async Task<IActionResult> ResponderComentario(int id, [FromBody] string respuesta)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null)
                return NotFound();

            comentario.Respuesta = respuesta;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
