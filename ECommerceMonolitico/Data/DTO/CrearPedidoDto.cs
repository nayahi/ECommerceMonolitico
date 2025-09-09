namespace ECommerceMonolitico.Data.DTO
{
    public class CrearPedidoDto
    {
        public int UsuarioId { get; set; }
        public string DireccionEnvio { get; set; }
        public string MetodoPago { get; set; }
        public List<DetallePedidoDto> Detalles { get; set; }
    }
}
