namespace ECommerceMonolitico.Servicios
{
    public interface IInventarioService
    {
        Task NotificarCambioStock(int productoId, int cantidad);
    }
}
