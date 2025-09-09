namespace ECommerceMonolitico.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Estado { get; set; } // Pendiente, Procesando, Enviado, Entregado
        public decimal Total { get; set; }
        public string DireccionEnvio { get; set; }
        public List<DetallePedido> Detalles { get; set; }
        public Pago Pago { get; set; }
    }
}
