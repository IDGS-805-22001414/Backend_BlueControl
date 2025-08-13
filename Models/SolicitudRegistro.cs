using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Models
{
    public class SolicitudRegistro
    {
        [Key]
        public int IdSolicitud { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string Usuario { get; set; } = string.Empty;

        public string Estado { get; set; } = "Pendiente";

        public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
    }
}
