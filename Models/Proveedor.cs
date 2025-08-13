using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Models
{
    public class Proveedor
    {
        [Key]
        public int IdProveedor { get; set; }

        [Required]
        public string? Nombre { get; set; }

        [StringLength(100)]
        public string? Contacto { get; set; }

        [StringLength(15)]
        public string? Telefono { get; set; }
    }
}
