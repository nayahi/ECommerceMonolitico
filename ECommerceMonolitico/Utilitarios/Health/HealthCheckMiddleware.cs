namespace ECommerceMonolitico.Utilitarios.Health
{
    public class HealthCheckMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly SharedSystemState _systemState;

        public HealthCheckMiddleware(RequestDelegate next, SharedSystemState systemState)
        {
            _next = next;
            _systemState = systemState;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Bypass para endpoints de reset
            if (context.Request.Path.Value.Contains("/test/reset"))
            {
                await _next(context);
                return;
            }

            try
            {
                // Verificar salud del sistema antes de procesar cualquier request
                _systemState.CheckSystemHealth();
                await _next(context);
            }
            catch (SystemCorruptedException ex)
            {
                context.Response.StatusCode = 503; // Service Unavailable
                await context.Response.WriteAsync($"SISTEMA NO DISPONIBLE: {ex.Message}");
            }
        }
    }
}
