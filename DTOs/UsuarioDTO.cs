namespace BlueControlAPI.DTOs
{
    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}
