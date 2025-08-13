namespace BlueControlWeb.DTOs
{
    public class CotizacionDTO
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public bool IncluyeInstalacion { get; set; }
        public string DireccionEnvio { get; set; } = null!;
        public string NombreUsuario { get; set; } = null!;
    }
}
