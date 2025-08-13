using BlueControlAPI.Models;

namespace BlueControlAPI.Services
{
    public interface IMovimientoInventarioService
    {
        Task RegistrarSalidaAsync(int idMateriaPrima, int cantidad, decimal costoUnitario, int stockFinal);
    }
}
