using System.Diagnostics;
using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;
using ECommerceMonolitico.Servicios;
using ECommerceMonolitico.Utilitarios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMonolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly ECommerceDbContext _context;
        private readonly IUsuarioService _usuarioService;
        private readonly ILogger<UsuariosController> _logger;
        private readonly SharedSystemState _systemState;
        private readonly DatabaseConnectionPool _connectionPool;

        public UsuariosController(
            ECommerceDbContext context,
            IUsuarioService usuarioService,
            ILogger<UsuariosController> logger,
            SharedSystemState systemState,
            DatabaseConnectionPool connectionPool)
        {
            _context = context;
            _usuarioService = usuarioService;
            _logger = logger;
            _systemState = systemState;
            _connectionPool = connectionPool;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            try
            {
                // Verificar salud del sistema
                _systemState.CheckSystemHealth();

                // Obtener conexión del pool
                var connection = await _connectionPool.GetConnectionAsync();

                try
                {
                    await Task.Delay(50); // Simular uso de conexión
                    var usuarios = await _context.Usuarios.ToListAsync();
                    return Ok(usuarios);
                }
                finally
                {
                    _connectionPool.ReleaseConnection(connection);
                }
            }
            catch (SystemCorruptedException)
            {
                throw; // El middleware lo manejará
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            try
            {
                _systemState.CheckSystemHealth();

                var usuario = await _usuarioService.ObtenerUsuario(id);
                if (usuario == null)
                {
                    return NotFound();
                }
                return usuario;
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<ActionResult<Usuario>> CreateUsuario(Usuario usuario)
        {
            try
            {
                _systemState.CheckSystemHealth();

                _logger.LogInformation($"Creando usuario: {usuario.Email}");

                var nuevoUsuario = await _usuarioService.CrearUsuario(usuario);

                return CreatedAtAction(nameof(GetUsuario), new { id = nuevoUsuario.Id }, nuevoUsuario);
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando usuario");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("validar-emails-masivo")]
        public async Task<ActionResult> ValidarEmailsMasivo()
        {
            try
            {
                _systemState.CheckSystemHealth();

                var usuarios = await _context.Usuarios.ToListAsync();
                var resultados = new List<object>();

                foreach (var usuario in usuarios)
                {
                    var esValido = await _usuarioService.ValidarEmail(usuario.Email);
                    resultados.Add(new
                    {
                        email = usuario.Email,
                        validoAntes = true,
                        validoAhora = esValido,
                        requiereAccion = !esValido
                    });
                }

                var afectados = resultados.Count(r => ((dynamic)r).requiereAccion);

                return Ok(new
                {
                    mensaje = "Validación masiva completada",
                    totalUsuarios = usuarios.Count,
                    usuariosAfectados = afectados,
                    detalles = resultados,
                    nota = afectados > 0 ?
                        "ALERTA: Usuarios con emails no conformes a GDPR detectados" :
                        "Todos los emails cumplen con GDPR"
                });
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }

        [HttpGet("{id}/descuento")]
        public async Task<ActionResult> ObtenerDescuento(int id)
        {
            try
            {
                _systemState.CheckSystemHealth();

                var descuento = await _usuarioService.CalcularDescuentoPremium(id);

                return Ok(new
                {
                    usuarioId = id,
                    descuentoPorcentaje = descuento * 100,
                    mensaje = descuento > 0 ?
                        $"Usuario premium: {descuento * 100}% de descuento" :
                        "Usuario regular: sin descuento"
                });
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }

        [HttpPut("{id}/validar-email")]
        public async Task<ActionResult<bool>> ValidarEmail(int id)
        {
            try
            {
                _systemState.CheckSystemHealth();

                var usuario = await _context.Usuarios.FindAsync(id);
                if (usuario == null)
                {
                    return NotFound();
                }

                var esValido = await _usuarioService.ValidarEmail(usuario.Email);

                if (!esValido)
                {
                    usuario.Activo = false;
                    await _context.SaveChangesAsync();
                    _logger.LogWarning($"Email inválido detectado para usuario {id}");
                }

                return Ok(esValido);
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            try
            {
                _systemState.CheckSystemHealth();

                var usuario = await _context.Usuarios.FindAsync(id);
                if (usuario == null)
                {
                    return NotFound();
                }

                var tienePedidos = await _context.Pedidos.AnyAsync(p => p.UsuarioId == id);
                if (tienePedidos)
                {
                    return BadRequest("No se puede eliminar usuario con pedidos existentes");
                }

                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (SystemCorruptedException)
            {
                throw;
            }
        }
    }
    //v2
    //[ApiController]
    //[Route("api/[controller]")]
    //public class UsuariosController : ControllerBase
    //{
    //    private readonly ECommerceDbContext _context;
    //    private readonly IUsuarioService _usuarioService;
    //    private readonly ILogger<UsuariosController> _logger;

    //    public UsuariosController(
    //        ECommerceDbContext context,
    //        IUsuarioService usuarioService,
    //        ILogger<UsuariosController> logger)
    //    {
    //        _context = context;
    //        _usuarioService = usuarioService;
    //        _logger = logger;
    //    }

    //    // ENDPOINT PARA DEMOSTRAR EL PROBLEMA
    //    [HttpGet("validar-emails-masivo")]
    //    public async Task<ActionResult> ValidarEmailsMasivo()
    //    {
    //        // Simular validación masiva de emails existentes
    //        var usuarios = await _context.Usuarios.ToListAsync();
    //        var resultados = new List<object>();

    //        foreach (var usuario in usuarios)
    //        {
    //            var esValido = await _usuarioService.ValidarEmail(usuario.Email);
    //            resultados.Add(new
    //            {
    //                email = usuario.Email,
    //                validoAntes = true, // Todos eran válidos antes
    //                validoAhora = esValido,
    //                requiereAccion = !esValido
    //            });
    //        }

    //        var afectados = resultados.Count(r => ((dynamic)r).requiereAccion);

    //        return Ok(new
    //        {
    //            mensaje = "Validación masiva completada",
    //            totalUsuarios = usuarios.Count,
    //            usuariosAfectados = afectados,
    //            detalles = resultados,
    //            nota = afectados > 0 ?
    //                "ALERTA: Usuarios con emails no conformes a GDPR detectados" :
    //                "Todos los emails cumplen con GDPR"
    //        });
    //    }

    //    [HttpGet("{id}/descuento")]
    //    public async Task<ActionResult> ObtenerDescuento(int id)
    //    {
    //        var descuento = await _usuarioService.CalcularDescuentoPremium(id);

    //        return Ok(new
    //        {
    //            usuarioId = id,
    //            descuentoPorcentaje = descuento * 100,
    //            mensaje = descuento > 0 ?
    //                $"Usuario premium: {descuento * 100}% de descuento" :
    //                "Usuario regular: sin descuento"
    //        });
    //    }

    //    [HttpGet]
    //    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
    //    {
    //        return await _context.Usuarios.ToListAsync();
    //    }

    //    [HttpGet("{id}")]
    //    public async Task<ActionResult<Usuario>> GetUsuario(int id)
    //    {
    //        var usuario = await _usuarioService.ObtenerUsuario(id);
    //        if (usuario == null)
    //        {
    //            return NotFound();
    //        }
    //        return usuario;
    //    }

    //    [HttpPost]
    //    public async Task<ActionResult<Usuario>> CreateUsuario(Usuario usuario)
    //    {
    //        try
    //        {
    //            _logger.LogInformation($"Creando usuario: {usuario.Email}");

    //            // Este método contiene un bug que puede afectar todo el sistema
    //            var nuevoUsuario = await _usuarioService.CrearUsuario(usuario);

    //            return CreatedAtAction(nameof(GetUsuario), new { id = nuevoUsuario.Id }, nuevoUsuario);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error creando usuario");
    //            return BadRequest(ex.Message);
    //        }
    //    }

    //    [HttpPut("{id}/validar-email")]
    //    public async Task<ActionResult<bool>> ValidarEmail(int id)
    //    {
    //        var usuario = await _context.Usuarios.FindAsync(id);
    //        if (usuario == null)
    //        {
    //            return NotFound();
    //        }

    //        // Cambio menor que requiere despliegue completo
    //        var esValido = await _usuarioService.ValidarEmail(usuario.Email);

    //        if (!esValido)
    //        {
    //            usuario.Activo = false;
    //            await _context.SaveChangesAsync();
    //            _logger.LogWarning($"Email inválido detectado para usuario {id}");
    //        }

    //        return Ok(esValido);
    //    }

    //    [HttpDelete("{id}")]
    //    public async Task<IActionResult> DeleteUsuario(int id)
    //    {
    //        var usuario = await _context.Usuarios.FindAsync(id);
    //        if (usuario == null)
    //        {
    //            return NotFound();
    //        }

    //        // Verificar si tiene pedidos (acoplamiento fuerte)
    //        var tienePedidos = await _context.Pedidos.AnyAsync(p => p.UsuarioId == id);
    //        if (tienePedidos)
    //        {
    //            return BadRequest("No se puede eliminar usuario con pedidos existentes");
    //        }

    //        _context.Usuarios.Remove(usuario);
    //        await _context.SaveChangesAsync();

    //        return NoContent();
    //    }
    //}

    //v1
    //[ApiController]
    //[Route("api/[controller]")]
    //public class UsuariosController : ControllerBase
    //{
    //    private readonly ECommerceDbContext _context;
    //    private readonly IUsuarioService _usuarioService;
    //    private readonly ILogger<UsuariosController> _logger;

    //    public UsuariosController(
    //        ECommerceDbContext context,
    //        IUsuarioService usuarioService,
    //        ILogger<UsuariosController> logger)
    //    {
    //        _context = context;
    //        _usuarioService = usuarioService;
    //        _logger = logger;
    //    }

    //    [HttpGet]
    //    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
    //    {
    //        return await _context.Usuarios.ToListAsync();
    //    }

    //    [HttpGet("{id}")]
    //    public async Task<ActionResult<Usuario>> GetUsuario(int id)
    //    {
    //        var usuario = await _usuarioService.ObtenerUsuario(id);
    //        if (usuario == null)
    //        {
    //            return NotFound();
    //        }
    //        return usuario;
    //    }

    //    [HttpPost]
    //    public async Task<ActionResult<Usuario>> CreateUsuario(Usuario usuario)
    //    {
    //        try
    //        {
    //            _logger.LogInformation($"Creando usuario: {usuario.Email}");

    //            // Este método contiene un bug que puede afectar todo el sistema
    //            var nuevoUsuario = await _usuarioService.CrearUsuario(usuario);

    //            return CreatedAtAction(nameof(GetUsuario), new { id = nuevoUsuario.Id }, nuevoUsuario);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error creando usuario");
    //            return BadRequest(ex.Message);
    //        }
    //    }

    //    [HttpPut("{id}/validar-email")]
    //    public async Task<ActionResult<bool>> ValidarEmail(int id)
    //    {
    //        var usuario = await _context.Usuarios.FindAsync(id);
    //        if (usuario == null)
    //        {
    //            return NotFound();
    //        }

    //        // Cambio menor que requiere despliegue completo
    //        var esValido = await _usuarioService.ValidarEmail(usuario.Email);

    //        if (!esValido)
    //        {
    //            usuario.Activo = false;
    //            await _context.SaveChangesAsync();
    //            _logger.LogWarning($"Email inválido detectado para usuario {id}");
    //        }

    //        return Ok(esValido);
    //    }

    //    [HttpDelete("{id}")]
    //    public async Task<IActionResult> DeleteUsuario(int id)
    //    {
    //        var usuario = await _context.Usuarios.FindAsync(id);
    //        if (usuario == null)
    //        {
    //            return NotFound();
    //        }

    //        // Verificar si tiene pedidos (acoplamiento fuerte)
    //        var tienePedidos = await _context.Pedidos.AnyAsync(p => p.UsuarioId == id);
    //        if (tienePedidos)
    //        {
    //            return BadRequest("No se puede eliminar usuario con pedidos existentes");
    //        }

    //        _context.Usuarios.Remove(usuario);
    //        await _context.SaveChangesAsync();

    //        return NoContent();
    //    }
    //}
}
