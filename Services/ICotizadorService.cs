using BlueControlAPI.DTOs;


namespace BlueControlAPI.Services
{
    public interface ICotizadorService
    {
        CotizacionResultadoDTO CalcularCostoDeProducto(int idProducto);
    }
}
