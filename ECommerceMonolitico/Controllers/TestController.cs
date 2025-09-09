using System.Diagnostics;
using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;
using ECommerceMonolitico.Utilitarios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMonolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly PerformanceSimulator _performanceSimulator;
        private readonly ECommerceDbContext _context;

        public TestController(PerformanceSimulator performanceSimulator, ECommerceDbContext context)
        {
            _performanceSimulator = performanceSimulator;
            _context = context;
        }

        [HttpPost("reset-performance")]
        public IActionResult ResetPerformance()
        {
            _performanceSimulator.ResetCounter();

            // Forzar garbage collection para limpiar memoria
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            return Ok(new
            {
                message = "Sistema reiniciado",
                timestamp = DateTime.Now
            });
        }

        [HttpGet("system-status")]
        public IActionResult GetSystemStatus()
        {
            var status = new
            {
                ActiveSearches = _performanceSimulator.GetActiveSearchCount(),
                MemoryUsedMB = GC.GetTotalMemory(false) / 1024 / 1024,
                Gen0Collections = GC.CollectionCount(0),
                Gen1Collections = GC.CollectionCount(1),
                Gen2Collections = GC.CollectionCount(2),
                ThreadCount = Process.GetCurrentProcess().Threads.Count,
                Timestamp = DateTime.Now
            };

            return Ok(status);
        }

        [HttpPost("simular-carga-extrema")]
        public async Task<IActionResult> SimularCargaExtrema()
        {
            var tasks = new List<Task>();

            // Lanzar 20 búsquedas simultáneas
            for (int i = 0; i < 20; i++)
            {
                tasks.Add(Task.Run(async () =>
                {
                    await _performanceSimulator.SimularCargaPesada();
                }));
            }

            await Task.WhenAll(tasks);

            return Ok(new
            {
                message = "Carga extrema aplicada",
                searchesSimulated = 20
            });
        }

        [HttpGet("database-stats")]
        public async Task<IActionResult> GetDatabaseStats()
        {
            var stats = new
            {
                Productos = await _context.Productos.CountAsync(),
                Usuarios = await _context.Usuarios.CountAsync(),
                Pedidos = await _context.Pedidos.CountAsync(),
                DetallesPedido = await _context.DetallesPedido.CountAsync(),
                Pagos = await _context.Pagos.CountAsync()
            };

            return Ok(stats);
        }

        [HttpPost("simular-bug-pagos")]
        public IActionResult SimularBugPagos()
        {
            // Simular un bug crítico en el módulo de pagos
            throw new Exception("Error crítico en el procesamiento de pagos - Sistema comprometido");
        }
    }

    //Version anterior con degradacion global limitada a solo busquedas 
    //[ApiController]
    //[Route("api/[controller]")]
    //public class TestController : ControllerBase
    //{
    //    private readonly PerformanceSimulator _performanceSimulator;
    //    private readonly ECommerceDbContext _context;

    //    public TestController(PerformanceSimulator performanceSimulator, ECommerceDbContext context)
    //    {
    //        _performanceSimulator = performanceSimulator;
    //        _context = context;
    //    }

    //    [HttpPost("reset-performance")]
    //    public IActionResult ResetPerformance()
    //    {
    //        _performanceSimulator.ResetCounter();
    //        return Ok("Contador de rendimiento reiniciado");
    //    }

    //    [HttpGet("database-stats")]
    //    public async Task<IActionResult> GetDatabaseStats()
    //    {
    //        var stats = new
    //        {
    //            Productos = await _context.Productos.CountAsync(),
    //            Usuarios = await _context.Usuarios.CountAsync(),
    //            Pedidos = await _context.Pedidos.CountAsync(),
    //            DetallesPedido = await _context.DetallesPedido.CountAsync(),
    //            Pagos = await _context.Pagos.CountAsync()
    //        };

    //        return Ok(stats);
    //    }

    //    [HttpPost("simular-bug-pagos")]
    //    public IActionResult SimularBugPagos()
    //    {
    //        // Simular un bug crítico en el módulo de pagos
    //        throw new Exception("Error crítico en el procesamiento de pagos - Sistema comprometido");
    //    }
    //}
}
