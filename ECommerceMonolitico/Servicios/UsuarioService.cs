using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;

namespace ECommerceMonolitico.Servicios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ECommerceDbContext _context;

        // SIMULACIÓN: Variable que representa una regla de negocio que cambió
        // En producción esto vendría de configuración o base de datos
        private static readonly DateTime NUEVO_REQUERIMIENTO_FECHA = new DateTime(2025, 1, 15);

        public UsuarioService(ECommerceDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> ObtenerUsuario(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task<Usuario> CrearUsuario(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        // ESCENARIO 1: Cambio en validación de email por nueva regulación
        public async Task<bool> ValidarEmail(string email)
        {
            // VERSIÓN ORIGINAL (comentada):
            return await Task.FromResult(email.Contains("@") && email.Contains("."));

            #region Cambio a aplicar en demo
            // NUEVA VERSIÓN: Por regulación GDPR, rechazar dominios no europeos
            // Este es un cambio MENOR de 2 líneas que requiere redesplegar TODO
            //var dominiosPermitidos = new[] { ".es", ".fr", ".de", ".it", ".eu", ".co.uk" };
            //var esValido = email.Contains("@") &&
            //               dominiosPermitidos.Any(dominio => email.EndsWith(dominio));

            //// Log para mostrar el cambio
            //if (!esValido)
            //{
            //    Console.WriteLine($"[NUEVA VALIDACIÓN GDPR] Email rechazado: {email}");
            //}

            //return await Task.FromResult(esValido);
            #endregion Cambio a aplicar en demo
        }

        // ESCENARIO 2: Cambio en cálculo de descuentos (afecta a usuarios premium)
        public async Task<decimal> CalcularDescuentoPremium(int usuarioId)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null) return 0;

            // VERSIÓN ORIGINAL (comentada):
            return usuario.Rol == "Premium" ? 0.10m : 0;

            // NUEVA VERSIÓN: Marketing quiere 15% de descuento para Premium
            // Cambio minimo que requiere parar TODO el sistema
            #region Cambio a aplicar en demo
            //return usuario.Rol == "Premium" ? 0.15m : 0;  // Cambió de 10% a 15%
            #endregion Cambio a aplicar en demo
        }
    }

    //V1
    //public class UsuarioService : IUsuarioService
    //{
    //    private readonly ECommerceDbContext _context;

    //    public UsuarioService(ECommerceDbContext context)
    //    {
    //        _context = context;
    //    }

    //    public async Task<Usuario> ObtenerUsuario(int id)
    //    {
    //        return await _context.Usuarios.FindAsync(id);
    //    }

    //    public async Task<Usuario> CrearUsuario(Usuario usuario)
    //    {
    //        // Bug intencional: validación de email incorrecta que afectará todo el sistema
    //        if (!ValidarEmailIncorrectamente(usuario.Email))
    //        {
    //            throw new Exception("Email inválido");
    //        }

    //        _context.Usuarios.Add(usuario);
    //        await _context.SaveChangesAsync();
    //        return usuario;
    //    }

    //    public async Task<bool> ValidarEmail(string email)
    //    {
    //        // ANTES: return await Task.FromResult(email.Contains("@"));
    //        return await Task.FromResult(email.Contains("@"));

    //        // Nueva validación que requiere despliegue completo
    //        return await Task.FromResult(!email.Contains("spam"));
    //    }

    //    private bool ValidarEmailIncorrectamente(string email)
    //    {
    //        // Bug: no valida correctamente emails con subdominios
    //        return email.Contains("@") && email.Contains(".");
    //    }
    //}
}
