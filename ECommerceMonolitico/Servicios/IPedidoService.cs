using ECommerceMonolitico.Models;

namespace ECommerceMonolitico.Servicios
{
    public interface IPedidoService
    {
        Task<Pedido> CrearPedido(Pedido pedido);
        Task<List<Pedido>> ObtenerPedidosUsuario(int usuarioId);
    }
}
