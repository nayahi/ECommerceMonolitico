using System.Diagnostics;
using ECommerceMonolitico.Data;
using ECommerceMonolitico.Data.DTO;
using ECommerceMonolitico.Models;
using ECommerceMonolitico.Servicios;
using ECommerceMonolitico.Utilitarios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMonolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly ECommerceDbContext _context;
        private readonly IPedidoService _pedidoService;
        private readonly ILogger<PedidosController> _logger;
        private readonly SharedSystemState _systemState;
        private readonly DatabaseConnectionPool _connectionPool;

        public PedidosController(
            ECommerceDbContext context,
            IPedidoService pedidoService,
            ILogger<PedidosController> logger,
            SharedSystemState systemState,
            DatabaseConnectionPool connectionPool)
        {
            _context = context;
            _pedidoService = pedidoService;
            _logger = logger;
            _systemState = systemState;
            _connectionPool = connectionPool;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            try
            {
                _systemState.CheckSystemHealth();

                var connection = await _connectionPool.GetConnectionAsync();

                try
                {
                    await Task.Delay(50);

                    var pedidos = await _context.Pedidos
                        .Include(p => p.Usuario)
                        .Include(p => p.Detalles)
                        .ThenInclude(d => d.Producto)
                        .Include(p => p.Pago)
                        .ToListAsync();

                    return Ok(pedidos);
                }
                finally
                {
                    _connectionPool.ReleaseConnection(connection);
                }
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            try
            {
                _systemState.CheckSystemHealth();

                var pedido = await _context.Pedidos
                    .Include(p => p.Usuario)
                    .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                    .Include(p => p.Pago)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (pedido == null)
                {
                    return NotFound();
                }

                return pedido;
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidosUsuario(int usuarioId)
        {
            try
            {
                _systemState.CheckSystemHealth();

                var pedidos = await _pedidoService.ObtenerPedidosUsuario(usuarioId);
                return Ok(pedidos);
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<ActionResult<Pedido>> CreatePedido(CrearPedidoDto pedidoDto)
        {
            try
            {
                _systemState.CheckSystemHealth();

                _logger.LogInformation($"Creando pedido para usuario {pedidoDto.UsuarioId}");

                var pedido = new Pedido
                {
                    UsuarioId = pedidoDto.UsuarioId,
                    FechaPedido = DateTime.Now,
                    Estado = "Pendiente",
                    DireccionEnvio = pedidoDto.DireccionEnvio,
                    Detalles = pedidoDto.Detalles.Select(d => new DetallePedido
                    {
                        ProductoId = d.ProductoId,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Cantidad * d.PrecioUnitario
                    }).ToList(),
                    Pago = new Pago
                    {
                        MetodoPago = pedidoDto.MetodoPago,
                        EstadoPago = "Pendiente",
                        NumeroTransaccion = Guid.NewGuid().ToString()
                    }
                };

                pedido.Total = pedido.Detalles.Sum(d => d.Subtotal);

                var pedidoCreado = await _pedidoService.CrearPedido(pedido);

                _logger.LogInformation($"Pedido {pedidoCreado.Id} creado exitosamente");

                return CreatedAtAction(nameof(GetPedido), new { id = pedidoCreado.Id }, pedidoCreado);
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando pedido");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> UpdateEstadoPedido(int id, [FromBody] string nuevoEstado)
        {
            try
            {
                _systemState.CheckSystemHealth();

                var pedido = await _context.Pedidos.FindAsync(id);
                if (pedido == null)
                {
                    return NotFound();
                }

                pedido.Estado = nuevoEstado;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Estado del pedido {id} actualizado a {nuevoEstado}");

                return NoContent();
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }
    }
    //V1
    //[ApiController]
    //[Route("api/[controller]")]
    //public class PedidosController : ControllerBase
    //{
    //    private readonly ECommerceDbContext _context;
    //    private readonly IPedidoService _pedidoService;
    //    private readonly ILogger<PedidosController> _logger;

    //    public PedidosController(
    //        ECommerceDbContext context,
    //        IPedidoService pedidoService,
    //        ILogger<PedidosController> logger)
    //    {
    //        _context = context;
    //        _pedidoService = pedidoService;
    //        _logger = logger;
    //    }

    //    [HttpGet]
    //    public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
    //    {
    //        // Query compleja que cruza múltiples tablas
    //        return await _context.Pedidos
    //            .Include(p => p.Usuario)
    //            .Include(p => p.Detalles)
    //            .ThenInclude(d => d.Producto)
    //            .Include(p => p.Pago)
    //            .ToListAsync();
    //    }

    //    [HttpGet("{id}")]
    //    public async Task<ActionResult<Pedido>> GetPedido(int id)
    //    {
    //        var pedido = await _context.Pedidos
    //            .Include(p => p.Usuario)
    //            .Include(p => p.Detalles)
    //            .ThenInclude(d => d.Producto)
    //            .Include(p => p.Pago)
    //            .FirstOrDefaultAsync(p => p.Id == id);

    //        if (pedido == null)
    //        {
    //            return NotFound();
    //        }

    //        return pedido;
    //    }

    //    [HttpGet("usuario/{usuarioId}")]
    //    public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidosUsuario(int usuarioId)
    //    {
    //        var pedidos = await _pedidoService.ObtenerPedidosUsuario(usuarioId);
    //        return Ok(pedidos);
    //    }

    //    [HttpPost]
    //    public async Task<ActionResult<Pedido>> CreatePedido(CrearPedidoDto pedidoDto)
    //    {
    //        try
    //        {
    //            _logger.LogInformation($"Creando pedido para usuario {pedidoDto.UsuarioId}");

    //            var pedido = new Pedido
    //            {
    //                UsuarioId = pedidoDto.UsuarioId,
    //                FechaPedido = DateTime.Now,
    //                Estado = "Pendiente",
    //                DireccionEnvio = pedidoDto.DireccionEnvio,
    //                Detalles = pedidoDto.Detalles.Select(d => new DetallePedido
    //                {
    //                    ProductoId = d.ProductoId,
    //                    Cantidad = d.Cantidad,
    //                    PrecioUnitario = d.PrecioUnitario,
    //                    Subtotal = d.Cantidad * d.PrecioUnitario
    //                }).ToList(),
    //                Pago = new Pago
    //                {
    //                    MetodoPago = pedidoDto.MetodoPago,
    //                    EstadoPago = "Pendiente",
    //                    NumeroTransaccion = Guid.NewGuid().ToString()
    //                }
    //            };

    //            pedido.Total = pedido.Detalles.Sum(d => d.Subtotal);

    //            // Esta operación involucra múltiples servicios y transacciones
    //            var pedidoCreado = await _pedidoService.CrearPedido(pedido);

    //            _logger.LogInformation($"Pedido {pedidoCreado.Id} creado exitosamente");

    //            return CreatedAtAction(nameof(GetPedido), new { id = pedidoCreado.Id }, pedidoCreado);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error creando pedido");
    //            return BadRequest(ex.Message);
    //        }
    //    }

    //    [HttpPut("{id}/estado")]
    //    public async Task<IActionResult> UpdateEstadoPedido(int id, [FromBody] string nuevoEstado)
    //    {
    //        var pedido = await _context.Pedidos.FindAsync(id);
    //        if (pedido == null)
    //        {
    //            return NotFound();
    //        }

    //        pedido.Estado = nuevoEstado;
    //        await _context.SaveChangesAsync();

    //        _logger.LogInformation($"Estado del pedido {id} actualizado a {nuevoEstado}");

    //        return NoContent();
    //    }
    //}
}
