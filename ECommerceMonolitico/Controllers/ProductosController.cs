using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;
using ECommerceMonolitico.Servicios;
using ECommerceMonolitico.Utilitarios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMonolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ECommerceDbContext _context;
        private readonly IProductoService _productoService;
        private readonly ILogger<ProductosController> _logger;
        private readonly SharedSystemState _systemState;
        private readonly DatabaseConnectionPool _connectionPool;

        public ProductosController(
            ECommerceDbContext context,
            IProductoService productoService,
            ILogger<ProductosController> logger,
            SharedSystemState systemState,
            DatabaseConnectionPool connectionPool)
        {
            _context = context;
            _productoService = productoService;
            _logger = logger;
            _systemState = systemState;
            _connectionPool = connectionPool;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            try
            {
                // Verificar salud del sistema
                _systemState.CheckSystemHealth();

                // Obtener conexión del pool compartido
                var connection = await _connectionPool.GetConnectionAsync();

                try
                {
                    _logger.LogInformation("Obteniendo todos los productos");

                    // Simular uso de la conexión
                    await Task.Delay(50);

                    // Usar el contexto para obtener productos
                    var productos = await _context.Productos.ToListAsync();

                    return Ok(productos);
                }
                finally
                {
                    _connectionPool.ReleaseConnection(connection);
                }
            }
            catch (SystemCorruptedException ex)
            {
                _logger.LogError(ex, "Sistema corrupto al obtener productos");
                throw; // El middleware lo manejará
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo productos");
                throw;
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            try
            {
                // Verificar salud del sistema
                _systemState.CheckSystemHealth();

                var producto = await _productoService.ObtenerProducto(id);
                if (producto == null)
                {
                    _logger.LogWarning($"Producto {id} no encontrado");
                    return NotFound();
                }
                return producto;
            }
            catch (SystemCorruptedException)
            {
                throw; // El middleware lo manejará
            }
        }

        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Producto>>> BuscarProductos([FromQuery] string termino)
        {
            try
            {
                // Verificar salud del sistema
                _systemState.CheckSystemHealth();

                _logger.LogInformation($"Búsqueda de productos: {termino}");

                var productos = await _productoService.BuscarProductos(termino);

                _logger.LogInformation($"Búsqueda completada: {productos.Count} productos encontrados");
                return Ok(productos);
            }
            catch (SystemCorruptedException)
            {
                throw; // El middleware lo manejará
            }
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> CreateProducto(Producto producto)
        {
            try
            {
                // Verificar salud del sistema
                _systemState.CheckSystemHealth();

                _logger.LogInformation($"Creando producto: {producto.Nombre}");

                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
            }
            catch (SystemCorruptedException)
            {
                throw; // El middleware lo manejará
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProducto(int id, Producto producto)
        {
            try
            {
                // Verificar salud del sistema
                _systemState.CheckSystemHealth();

                if (id != producto.Id)
                {
                    return BadRequest();
                }

                _context.Entry(producto).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                    _logger.LogInformation($"Producto {id} actualizado");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoExists(id))
                    {
                        return NotFound();
                    }
                    throw;
                }

                return NoContent();
            }
            catch (SystemCorruptedException)
            {
                throw; // El middleware lo manejará
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            try
            {
                // Verificar salud del sistema
                _systemState.CheckSystemHealth();

                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                {
                    return NotFound();
                }

                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Producto {id} eliminado");
                return NoContent();
            }
            catch (SystemCorruptedException)
            {
                throw; // El middleware lo manejará
            }
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }
    }

    //[ApiController]
    //[Route("api/[controller]")]
    //public class ProductosController : ControllerBase
    //{

    //    private readonly SharedSystemState _systemState;
    //    private readonly DatabaseConnectionPool _connectionPool;

    //    private readonly ECommerceDbContext _context;
    //    private readonly IProductoService _productoService;
    //    private readonly ILogger<ProductosController> _logger;

    //    public ProductosController(
    //        ECommerceDbContext context,
    //        IProductoService productoService,
    //        ILogger<ProductosController> logger)
    //    {
    //        _context = context;
    //        _productoService = productoService;
    //        _logger = logger;
    //    }

    //    [HttpGet]
    //    public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
    //    {
    //        _systemState.CheckSystemHealth();

    //        // Obtener conexión del pool compartido
    //        var connection = await _connectionPool.GetConnectionAsync();

    //        try
    //        {
    //            // Simular query a base de datos
    //            await Task.Delay(50);
    //            return await _context.Productos.ToListAsync();
    //        }
    //        finally
    //        {
    //            _connectionPool.ReleaseConnection(connection);
    //        }

    //        //_logger.LogInformation("Obteniendo todos los productos");
    //        //return await _context.Productos.ToListAsync();
    //    }

    //    [HttpGet("{id}")]
    //    public async Task<ActionResult<Producto>> GetProducto(int id)
    //    {
    //        var producto = await _productoService.ObtenerProducto(id);
    //        if (producto == null)
    //        {
    //            _logger.LogWarning($"Producto {id} no encontrado");
    //            return NotFound();
    //        }
    //        return producto;
    //    }

    //    [HttpGet("buscar")]
    //    public async Task<ActionResult<IEnumerable<Producto>>> BuscarProductos([FromQuery] string termino)
    //    {
    //        _logger.LogInformation($"Búsqueda de productos: {termino}");

    //        // Esta operación causará degradación del sistema completo
    //        var productos = await _productoService.BuscarProductos(termino);

    //        _logger.LogInformation($"Búsqueda completada: {productos.Count} productos encontrados");
    //        return Ok(productos);
    //    }

    //    [HttpPost]
    //    public async Task<ActionResult<Producto>> CreateProducto(Producto producto)
    //    {
    //        _logger.LogInformation($"Creando producto: {producto.Nombre}");

    //        _context.Productos.Add(producto);
    //        await _context.SaveChangesAsync();

    //        return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
    //    }

    //    [HttpPut("{id}")]
    //    public async Task<IActionResult> UpdateProducto(int id, Producto producto)
    //    {
    //        if (id != producto.Id)
    //        {
    //            return BadRequest();
    //        }

    //        _context.Entry(producto).State = EntityState.Modified;

    //        try
    //        {
    //            await _context.SaveChangesAsync();
    //            _logger.LogInformation($"Producto {id} actualizado");
    //        }
    //        catch (DbUpdateConcurrencyException)
    //        {
    //            if (!ProductoExists(id))
    //            {
    //                return NotFound();
    //            }
    //            throw;
    //        }

    //        return NoContent();
    //    }

    //    [HttpDelete("{id}")]
    //    public async Task<IActionResult> DeleteProducto(int id)
    //    {
    //        var producto = await _context.Productos.FindAsync(id);
    //        if (producto == null)
    //        {
    //            return NotFound();
    //        }

    //        _context.Productos.Remove(producto);
    //        await _context.SaveChangesAsync();

    //        _logger.LogInformation($"Producto {id} eliminado");
    //        return NoContent();
    //    }

    //    private bool ProductoExists(int id)
    //    {
    //        return _context.Productos.Any(e => e.Id == id);
    //    }
    //}
}
