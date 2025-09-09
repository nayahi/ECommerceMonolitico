namespace ECommerceMonolitico.Servicios
{
    public interface IPagoService
    {
        Task<bool> ProcesarPago(decimal monto, string metodoPago);
        void SimularBugCritico(string tipoBug);
    }
}
