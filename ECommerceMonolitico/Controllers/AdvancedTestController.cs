using ECommerceMonolitico.Servicios;
using ECommerceMonolitico.Utilitarios;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMonolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdvancedTestController : ControllerBase
    {
        private readonly SharedSystemState _systemState;
        private readonly DatabaseConnectionPool _connectionPool;
        private readonly IPagoService _pagoService;

        public AdvancedTestController(
            SharedSystemState systemState,
            DatabaseConnectionPool connectionPool,
            IPagoService pagoService)
        {
            _systemState = systemState;
            _connectionPool = connectionPool;
            _pagoService = pagoService;
        }

        [HttpPost("simular-bug-pagos/{tipoBug}")]
        public IActionResult SimularBugPagos(string tipoBug)
        {
            var tiposValidos = new[] { "memory-leak", "connection-leak", "infinite-loop", "corrupt-state", "poison-pool" };

            if (!tiposValidos.Contains(tipoBug))
            {
                return BadRequest($"Tipo de bug inválido. Opciones: {string.Join(", ", tiposValidos)}");
            }

            _pagoService.SimularBugCritico(tipoBug);

            return Ok(new
            {
                mensaje = $"Bug '{tipoBug}' activado en módulo de pagos",
                advertencia = "El sistema comenzará a degradarse y fallará en segundos",
                verificar = "Intente hacer cualquier otra operación en 5 segundos"
            });
        }

        [HttpPost("reset-system")]
        public IActionResult ResetSystem()
        {
            _systemState.ResetSystem();
            _connectionPool.ResetPool();

            // Forzar garbage collection
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            return Ok(new
            {
                mensaje = "Sistema restaurado completamente",
                estado = "Saludable",
                timestamp = DateTime.Now
            });
        }

        [HttpGet("health")]
        public IActionResult CheckHealth()
        {
            try
            {
                _systemState.CheckSystemHealth();
                return Ok(new
                {
                    estado = "Saludable",
                    mensaje = "Sistema operando normalmente"
                });
            }
            catch (SystemCorruptedException ex)
            {
                return StatusCode(503, new
                {
                    estado = "CRÍTICO",
                    mensaje = ex.Message,
                    requiereReset = true
                });
            }
        }
    }
}
