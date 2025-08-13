using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        public int IdCliente { get; set; }

        public int IdProducto { get; set; }

        public DateTime FechaVenta { get; set; } = DateTime.Now;

        public decimal Total { get; set; }
    }
}
