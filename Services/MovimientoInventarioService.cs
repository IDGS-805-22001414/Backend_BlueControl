using BlueControlAPI.Data;
using BlueControlAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BlueControlAPI.Services
{
    public class MovimientoInventarioService : IMovimientoInventarioService
    {
        private readonly BlueControlContext _context;

        public MovimientoInventarioService(BlueControlContext context)
        {
            _context = context;
        }

        public async Task RegistrarSalidaAsync(int idMateriaPrima, int cantidad, decimal costoUnitario, int stockFinal)
        {
            var movimiento = new MovimientoInventario
            {
                IdMateriaPrima = idMateriaPrima,
                Fecha = DateTime.Now,
                TipoMovimiento = "Salida",
                Cantidad = cantidad,
                CostoUnitario = costoUnitario,
                CostoPromedio = costoUnitario, 
                StockFinal = stockFinal
            };

            _context.MovimientosInventario.Add(movimiento);
            await _context.SaveChangesAsync();
        }
    }
}
