namespace BlueControlAPI.DTOs
{
    public class RegistroDTO
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public string Rol { get; set; } = "Cliente"; 
    }
}
