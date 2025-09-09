using System.Collections.Concurrent;
using System.Diagnostics;

namespace ECommerceMonolitico.Utilitarios
{
    public class PerformanceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly PerformanceSimulator _performanceSimulator;
        private static readonly ConcurrentDictionary<string, DateTime> _requestTracking = new();

        public PerformanceMiddleware(RequestDelegate next, PerformanceSimulator performanceSimulator)
        {
            _next = next;
            _performanceSimulator = performanceSimulator;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString();
            _requestTracking[requestId] = DateTime.Now;

            // Aplicar degradación global a TODAS las requests (excepto reset)
            if (!context.Request.Path.Value.Contains("/test/reset-performance"))
            {
                await _performanceSimulator.AplicarDegradacionGlobal();
            }

            // Simular límite de conexiones concurrentes
            if (_requestTracking.Count > 10)
            {
                Console.WriteLine($"[SOBRECARGA] Demasiadas conexiones concurrentes: {_requestTracking.Count}");
                await Task.Delay(1000); // Penalización adicional
            }

            try
            {
                await _next(context);
            }
            finally
            {
                _requestTracking.TryRemove(requestId, out _);
                sw.Stop();

                // Log de rendimiento
                var logLevel = sw.ElapsedMilliseconds switch
                {
                    < 100 => "✅ NORMAL",
                    < 500 => "⚠️ LENTO",
                    < 2000 => "⚠️ MUY LENTO",
                    _ => "❌ CRÍTICO"
                };

                Console.WriteLine($"[{logLevel}] {context.Request.Method} {context.Request.Path} - {sw.ElapsedMilliseconds}ms - Conexiones activas: {_requestTracking.Count}");
            }
        }
    }
}
