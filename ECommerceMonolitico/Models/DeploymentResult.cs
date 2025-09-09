namespace ECommerceMonolitico.Models
{
    public class DeploymentResult
    {
        public DateTime InicioDespliegue { get; set; }
        public DateTime FinDespliegue { get; set; }
        public double TiempoTotalSegundos { get; set; }
        public string TiposCambio { get; set; }
        public List<string> ServiciosAfectados { get; set; }
        public int PedidosPerdidos { get; set; }
        public decimal PerdidaEstimadaUSD { get; set; }
    }
}
