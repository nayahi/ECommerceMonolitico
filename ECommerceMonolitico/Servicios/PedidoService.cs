using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMonolitico.Servicios
{
    public class PedidoService : IPedidoService
    {
        private readonly ECommerceDbContext _context;
        private readonly IProductoService _productoService;
        private readonly IUsuarioService _usuarioService;
        private readonly IEmailService _emailService;
        private readonly IInventarioService _inventarioService;

        public PedidoService(
            ECommerceDbContext context,
            IProductoService productoService,
            IUsuarioService usuarioService,
            IEmailService emailService,
            IInventarioService inventarioService)
        {
            _context = context;
            _productoService = productoService;
            _usuarioService = usuarioService;
            _emailService = emailService;
            _inventarioService = inventarioService;
        }

        public async Task<Pedido> CrearPedido(Pedido pedido)
        {
            // Múltiples dependencias acopladas - problema para microservicios
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Validar usuario
                var usuario = await _usuarioService.ObtenerUsuario(pedido.UsuarioId);
                if (usuario == null) throw new Exception("Usuario no encontrado");

                // Validar y actualizar stock de cada producto
                foreach (var detalle in pedido.Detalles)
                {
                    var producto = await _productoService.ObtenerProducto(detalle.ProductoId);
                    if (producto == null) throw new Exception($"Producto {detalle.ProductoId} no encontrado");

                    if (producto.Stock < detalle.Cantidad)
                        throw new Exception($"Stock insuficiente para {producto.Nombre}");

                    await _productoService.ActualizarStock(detalle.ProductoId, detalle.Cantidad);

                    // Notificar al almacén
                    await _inventarioService.NotificarCambioStock(detalle.ProductoId, detalle.Cantidad);
                }

                // Procesar pago (simulado)
                if (pedido.Pago != null)
                {
                    pedido.Pago.EstadoPago = "Aprobado";
                    pedido.Pago.FechaPago = DateTime.Now;
                }

                // Guardar pedido
                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();

                // Enviar email de confirmación
                await _emailService.EnviarEmailConfirmacion(usuario.Email, pedido.Id);

                await transaction.CommitAsync();
                return pedido;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Pedido>> ObtenerPedidosUsuario(int usuarioId)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
                .Where(p => p.UsuarioId == usuarioId)
                .ToListAsync();
        }
    }
}
