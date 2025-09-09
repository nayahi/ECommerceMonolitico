namespace ECommerceMonolitico.Servicios
{
    public interface IEmailService
    {
        Task EnviarEmailConfirmacion(string email, int pedidoId);
    }
}
