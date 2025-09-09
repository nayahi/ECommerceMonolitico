using ECommerceMonolitico.Models;

namespace ECommerceMonolitico.Servicios
{
    public interface IUsuarioService
    {
        Task<Usuario> ObtenerUsuario(int id);
        Task<Usuario> CrearUsuario(Usuario usuario);
        Task<bool> ValidarEmail(string email);
        Task<decimal> CalcularDescuentoPremium(int usuarioId);
    }
}
