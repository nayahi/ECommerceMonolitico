using ECommerceMonolitico.Models;

namespace ECommerceMonolitico.Servicios
{
    public interface IProductoService
    {
        Task<List<Producto>> BuscarProductos(string termino);
        Task<Producto> ObtenerProducto(int id);
        Task<bool> ActualizarStock(int productoId, int cantidad);
    }
}
