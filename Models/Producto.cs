using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        [Required]
        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(200)]
        public string? Descripcion { get; set; }

      

      

        [StringLength(250)]
        public string? UrlImagen { get; set; }

        public int Stock { get; set; } = 0;

        public decimal CostoPromedio { get; set; } = 0;

        public ICollection<RecetaProducto> Recetas { get; set; }

    }
}
