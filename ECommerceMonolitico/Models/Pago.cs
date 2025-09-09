namespace ECommerceMonolitico.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; }
        public string MetodoPago { get; set; }
        public string EstadoPago { get; set; }
        public DateTime FechaPago { get; set; }
        public string NumeroTransaccion { get; set; }
    }
}
