namespace BlueControlAPI.Models.DTOs
{
    public class RecetaProductoDTO
    {
        public int? IdReceta { get; set; }  // ← Este es esencial, opcional en POST, requerido en PUT
        public int IdProducto { get; set; }
        public int IdMateriaPrima { get; set; }
        public decimal Cantidad { get; set; }
        public string UnidadMedida { get; set; } = string.Empty;
    }
}
