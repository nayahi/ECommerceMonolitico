namespace ECommerceMonolitico.Servicios
{
    public class EmailService : IEmailService
    {
        public async Task EnviarEmailConfirmacion(string email, int pedidoId)
        {
            // Simulación de envío de email
            await Task.Delay(500);
            Console.WriteLine($"Email enviado a {email} para pedido {pedidoId}");
        }
    }
}
