using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }  // <- Primary Key

        [Required]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        public string Contrasena { get; set; } = string.Empty;

        [Required]
        public string Rol { get; set; } = "Cliente";

        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty; 

        public bool IsActive { get; set; } = false; 

        public int CambiosNombre { get; set; } = 0;  

        public int CambiosContrasena { get; set; } = 0; 
    }
}
