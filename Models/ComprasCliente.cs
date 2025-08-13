using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueControlAPI.Models
{
    public class ComprasCliente
    {
        [Key]
        public int IdCompra { get; set; }

       
        [Required]
        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario Usuario { get; set; }


        [Required]
        public int IdProducto { get; set; }

        [ForeignKey("IdProducto")]
        public Producto Producto { get; set; }

       
        [Required]
        public int Cantidad { get; set; }

        
        [Required]
        public decimal PrecioPagado { get; set; }

       
        [StringLength(300)]
        public string? DireccionEnvio { get; set; }

       
        [StringLength(100)]
        public string? MetodoPago { get; set; }

        
        public DateTime FechaCompra { get; set; } = DateTime.Now;

      
        public bool Pagado { get; set; } = false;

      
        public string? UrlManualUsuario { get; set; }
        public string? UrlGarantia { get; set; }
        public string? UrlQRApp { get; set; }
    }
}
