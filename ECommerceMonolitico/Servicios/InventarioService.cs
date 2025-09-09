namespace ECommerceMonolitico.Servicios
{
    public class InventarioService : IInventarioService
    {
        public async Task NotificarCambioStock(int productoId, int cantidad)
        {
            // Simulación de notificación al sistema de inventario
            await Task.Delay(200);
            Console.WriteLine($"Inventario actualizado: Producto {productoId}, cantidad reducida en {cantidad}");
        }
    }
}
