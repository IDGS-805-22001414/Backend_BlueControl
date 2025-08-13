using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // para [ForeignKey]

namespace BlueControlAPI.Models
{
    public class Cotizacion
    {
        [Key]
        public int IdCotizacion { get; set; }

        [Required]
        public string NombreUsuario { get; set; } = null!;

        [Required]
        public int IdProducto { get; set; }

        [ForeignKey("IdProducto")]
        public Producto Producto { get; set; } = null!;  // Navegación al producto

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        public bool IncluyeInstalacion { get; set; } = false;

        [Required]
        [StringLength(250)]
        public string DireccionEnvio { get; set; } = null!;

        [Required]
        public decimal PrecioUnitario { get; set; }

        public decimal CostoInstalacion { get; set; } = 0;

        public decimal CostoEnvio { get; set; } = 0;

        [Required]
        public decimal Total { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
