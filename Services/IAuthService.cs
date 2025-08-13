using BlueControlAPI.DTOs;
using System.Threading.Tasks;

namespace BlueControlAPI.Services
{
    public interface IAuthService
    {
        Task<UsuarioDTO?> LoginAsync(LoginDTO login);
        Task<UsuarioDTO?> ValidarUsuario(LoginDTO login);
        Task<bool> RegistrarUsuario(RegistroDTO registro);
        Task<bool> CambiarEstadoUsuario(int idUsuario, bool nuevoEstado);
    }
}
