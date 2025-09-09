using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;
using ECommerceMonolitico.Utilitarios;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMonolitico.Servicios
{
    public class ProductoService : IProductoService
    {
        private readonly ECommerceDbContext _context;
        private readonly PerformanceSimulator _performanceSimulator;
        private static readonly SemaphoreSlim _dbSemaphore = new SemaphoreSlim(3, 3); // Limitar conexiones a BD

        public ProductoService(ECommerceDbContext context, PerformanceSimulator performanceSimulator)
        {
            _context = context;
            _performanceSimulator = performanceSimulator;
        }

        public async Task<List<Producto>> BuscarProductos(string termino)
        {
            Console.WriteLine($"[BÚSQUEDA] Iniciando búsqueda: '{termino}'");

            // Simular carga pesada que afecta TODO el sistema
            await _performanceSimulator.SimularCargaPesada();

            // Simular contención en la base de datos
            await _dbSemaphore.WaitAsync();
            try
            {
                // Simular query compleja no optimizada
                var productos = new List<Producto>();

                // Query 1: Búsqueda en nombre (simular table scan)
                await Task.Delay(200); // Simular latencia de BD
                var porNombre = await _context.Productos
                    .Where(p => p.Nombre.ToLower().Contains(termino.ToLower()))
                    .ToListAsync();
                productos.AddRange(porNombre);

                // Query 2: Búsqueda en descripción (otro table scan)
                await Task.Delay(200);
                var porDescripcion = await _context.Productos
                    .Where(p => p.Descripcion.ToLower().Contains(termino.ToLower())
                           && !porNombre.Contains(p))
                    .ToListAsync();
                productos.AddRange(porDescripcion);

                // Query 3: Búsqueda en categoría (más overhead)
                await Task.Delay(200);
                var porCategoria = await _context.Productos
                    .Where(p => p.Categoria.ToLower().Contains(termino.ToLower())
                           && !porNombre.Contains(p)
                           && !porDescripcion.Contains(p))
                    .ToListAsync();
                productos.AddRange(porCategoria);

                Console.WriteLine($"[BÚSQUEDA] Completada: {productos.Count} productos encontrados");
                return productos;
            }
            finally
            {
                _dbSemaphore.Release();
            }
        }

        public async Task<Producto> ObtenerProducto(int id)
        {
            // Esta operación también se ve afectada por la degradación global
            return await _context.Productos.FindAsync(id);
        }

        public async Task<bool> ActualizarStock(int productoId, int cantidad)
        {
            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) return false;

            producto.Stock -= cantidad;
            await _context.SaveChangesAsync();
            return true;
        }
    }
    //Version anterior con degradación global limitada
    //public class ProductoService : IProductoService
    //{
    //    private readonly ECommerceDbContext _context;
    //    private readonly PerformanceSimulator _performanceSimulator;

    //    public ProductoService(ECommerceDbContext context, PerformanceSimulator performanceSimulator)
    //    {
    //        _context = context;
    //        _performanceSimulator = performanceSimulator;
    //    }

    //    public async Task<List<Producto>> BuscarProductos(string termino)
    //    {
    //        // Simulación de búsqueda pesada que afecta todo el sistema
    //        await _performanceSimulator.SimularCargaPesada();

    //        return await _context.Productos
    //            .Where(p => p.Nombre.Contains(termino) || p.Descripcion.Contains(termino))
    //            .ToListAsync();
    //    }

    //    public async Task<Producto> ObtenerProducto(int id)
    //    {
    //        return await _context.Productos.FindAsync(id);
    //    }

    //    public async Task<bool> ActualizarStock(int productoId, int cantidad)
    //    {
    //        var producto = await _context.Productos.FindAsync(productoId);
    //        if (producto == null) return false;

    //        producto.Stock -= cantidad;
    //        await _context.SaveChangesAsync();
    //        return true;
    //    }
    //}
}
