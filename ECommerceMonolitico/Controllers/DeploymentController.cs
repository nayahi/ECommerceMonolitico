using System.Diagnostics;
using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;
using ECommerceMonolitico.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMonolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeploymentController : ControllerBase
    {
        private static bool _sistemaActualizado = false;
        private static DateTime _ultimoDespliegue = DateTime.Now;
        private readonly ILogger<DeploymentController> _logger;

        public DeploymentController(ILogger<DeploymentController> logger)
        {
            _logger = logger;
        }

        [HttpPost("simular-despliegue")]
        public async Task<ActionResult> SimularDespliegue([FromBody] CambioRequest cambio)
        {
            // Simular el proceso de despliegue
            var resultado = new DeploymentResult
            {
                InicioDespliegue = DateTime.Now,
                TiposCambio = cambio.Descripcion,
                ServiciosAfectados = new List<string>()
            };

            // PASO 1: Detener todos los servicios (5 segundos)
            resultado.ServiciosAfectados.Add("ProductosController - DETENIDO");
            resultado.ServiciosAfectados.Add("UsuariosController - DETENIDO");
            resultado.ServiciosAfectados.Add("PedidosController - DETENIDO");
            resultado.ServiciosAfectados.Add("PagosService - DETENIDO");
            await Task.Delay(2000);

            // PASO 2: Actualizar binarios (3 segundos)
            _logger.LogWarning("SISTEMA OFFLINE - Actualizando binarios...");
            await Task.Delay(3000);

            // PASO 3: Reiniciar servicios (5 segundos)
            _logger.LogWarning("SISTEMA OFFLINE - Reiniciando servicios...");
            await Task.Delay(5000);

            resultado.FinDespliegue = DateTime.Now;
            resultado.TiempoTotalSegundos = (resultado.FinDespliegue - resultado.InicioDespliegue).TotalSeconds;

            // Calcular impacto
            var pedidosPorSegundo = 2; // Promedio de pedidos
            resultado.PedidosPerdidos = (int)(resultado.TiempoTotalSegundos * pedidosPorSegundo);
            resultado.PerdidaEstimadaUSD = resultado.PedidosPerdidos * 150; // Ticket promedio $150

            _sistemaActualizado = true;
            _ultimoDespliegue = DateTime.Now;

            return Ok(resultado);
        }

        [HttpGet("historial-despliegues")]
        public ActionResult ObtenerHistorial()
        {
            // Simular historial de despliegues del último mes
            var historial = new[]
            {
            new { fecha = DateTime.Now.AddDays(-28), motivo = "Fix: Validación de tarjetas", downtime = 12, perdida = 3600 },
            new { fecha = DateTime.Now.AddDays(-21), motivo = "Feature: Nuevo método de pago", downtime = 15, perdida = 4500 },
            new { fecha = DateTime.Now.AddDays(-14), motivo = "Fix: Bug en cálculo de impuestos", downtime = 10, perdida = 3000 },
            new { fecha = DateTime.Now.AddDays(-7), motivo = "Update: Cambio texto botón", downtime = 11, perdida = 3300 },
            new { fecha = DateTime.Now, motivo = "Update: Validación emails GDPR", downtime = 10, perdida = 3000 }
        };

            return Ok(new
            {
                despliguesUltimoMes = historial.Length,
                tiempoTotalOffline = historial.Sum(h => h.downtime),
                perdidaTotalUSD = historial.Sum(h => h.perdida),
                promedioDowntime = historial.Average(h => h.downtime),
                historial = historial
            });
        }
    }
}
