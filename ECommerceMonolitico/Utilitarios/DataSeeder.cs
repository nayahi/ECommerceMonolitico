using ECommerceMonolitico.Data;
using ECommerceMonolitico.Models;

namespace ECommerceMonolitico.Utilitarios
{
    public static class DataSeeder
    {
        public static void Seed(ECommerceDbContext context)
        {
            if (context.Productos.Any())
            {
                return; // Ya hay datos
            }

            // Crear productos de prueba
            var productos = new List<Producto>
        {
            new Producto
            {
                Nombre = "Laptop Dell XPS 13",
                Descripcion = "Ultrabook de alta gama con procesador Intel i7",
                Precio = 1299.99m,
                Stock = 50,
                Categoria = "Electrónica",
                FechaCreacion = DateTime.Now.AddDays(-30),
                Activo = true
            },
            new Producto
            {
                Nombre = "Mouse Logitech MX Master 3",
                Descripcion = "Mouse ergonómico inalámbrico profesional",
                Precio = 99.99m,
                Stock = 200,
                Categoria = "Accesorios",
                FechaCreacion = DateTime.Now.AddDays(-25),
                Activo = true
            },
            new Producto
            {
                Nombre = "Teclado Mecánico Keychron K2",
                Descripcion = "Teclado mecánico compacto con switches brown",
                Precio = 79.99m,
                Stock = 150,
                Categoria = "Accesorios",
                FechaCreacion = DateTime.Now.AddDays(-20),
                Activo = true
            },
            new Producto
            {
                Nombre = "Monitor LG UltraWide 34\"",
                Descripcion = "Monitor ultrawide 34 pulgadas QHD",
                Precio = 599.99m,
                Stock = 30,
                Categoria = "Monitores",
                FechaCreacion = DateTime.Now.AddDays(-15),
                Activo = true
            },
            new Producto
            {
                Nombre = "Auriculares Sony WH-1000XM4",
                Descripcion = "Auriculares con cancelación de ruido premium",
                Precio = 349.99m,
                Stock = 75,
                Categoria = "Audio",
                FechaCreacion = DateTime.Now.AddDays(-10),
                Activo = true
            },
            new Producto
            {
                Nombre = "Webcam Logitech C920",
                Descripcion = "Webcam HD 1080p para videoconferencias",
                Precio = 79.99m,
                Stock = 100,
                Categoria = "Accesorios",
                FechaCreacion = DateTime.Now.AddDays(-5),
                Activo = true
            },
            new Producto
            {
                Nombre = "SSD Samsung 970 EVO 1TB",
                Descripcion = "Unidad de estado sólido NVMe M.2",
                Precio = 129.99m,
                Stock = 80,
                Categoria = "Almacenamiento",
                FechaCreacion = DateTime.Now.AddDays(-8),
                Activo = true
            },
            new Producto
            {
                Nombre = "Router WiFi 6 ASUS AX6000",
                Descripcion = "Router de alta velocidad WiFi 6",
                Precio = 299.99m,
                Stock = 40,
                Categoria = "Redes",
                FechaCreacion = DateTime.Now.AddDays(-12),
                Activo = true
            }
        };

            context.Productos.AddRange(productos);

            // Crear usuarios de prueba
            var usuarios = new List<Usuario>
        {

// Usuarios con emails europeos (válidos con nueva regulación)
            new Usuario
            {
                Email = "juan.perez@empresa.es",  // Válido - dominio español
                Nombre = "Juan",
                Apellido = "Pérez",
                PasswordHash = "hash123",
                FechaRegistro = DateTime.Now.AddDays(-60),
                Activo = true,
                Rol = "Premium"
            },
            new Usuario
            {
                Email = "marie.dubois@societe.fr",  // Válido - dominio francés
                Nombre = "Marie",
                Apellido = "Dubois",
                PasswordHash = "hash456",
                FechaRegistro = DateTime.Now.AddDays(-45),
                Activo = true,
                Rol = "Cliente"
            },
            // Usuarios con emails no europeos (inválidos con nueva regulación)
            new Usuario
            {
                Email = "john.doe@company.com",  // INVÁLIDO - dominio .com
                Nombre = "John",
                Apellido = "Doe",
                PasswordHash = "hash789",
                FechaRegistro = DateTime.Now.AddDays(-30),
                Activo = true,
                Rol = "Premium"
            },
            new Usuario
            {
                Email = "maria.silva@empresa.br",  // INVÁLIDO - dominio brasileño
                Nombre = "Maria",
                Apellido = "Silva",
                PasswordHash = "hash101",
                FechaRegistro = DateTime.Now.AddDays(-20),
                Activo = true,
                Rol = "Cliente"
            },
            new Usuario
            {
                Email = "admin@tienda.mx",  // INVÁLIDO - dominio mexicano
                Nombre = "Admin",
                Apellido = "Sistema",
                PasswordHash = "hash202",
                FechaRegistro = DateTime.Now.AddDays(-90),
                Activo = true,
                Rol = "Administrador"
            },
            //Usuarios originales (válidos con versión antigua)
            new Usuario
            {
                Email = "juan.perez@email.com",
                Nombre = "Juan",
                Apellido = "Pérez",
                PasswordHash = "hash123",
                FechaRegistro = DateTime.Now.AddDays(-60),
                Activo = true,
                Rol = "Cliente"
            },
            new Usuario
            {
                Email = "maria.garcia@email.com",
                Nombre = "María",
                Apellido = "García",
                PasswordHash = "hash456",
                FechaRegistro = DateTime.Now.AddDays(-45),
                Activo = true,
                Rol = "Cliente"
            },
            new Usuario
            {
                Email = "admin@ecommerce.com",
                Nombre = "Admin",
                Apellido = "Sistema",
                PasswordHash = "hash789",
                FechaRegistro = DateTime.Now.AddDays(-90),
                Activo = true,
                Rol = "Administrador"
            }
        };

            context.Usuarios.AddRange(usuarios);
            context.SaveChanges();

            Console.WriteLine($"Base de datos inicializada con {usuarios.Count} usuarios");
            Console.WriteLine($"- Emails europeos (válidos): {usuarios.Count(u => u.Email.EndsWith(".es") || u.Email.EndsWith(".fr"))}");
            Console.WriteLine($"- Emails no europeos (serán inválidos): {usuarios.Count(u => u.Email.EndsWith(".com") || u.Email.EndsWith(".br") || u.Email.EndsWith(".mx"))}");


            // Crear algunos pedidos de prueba
            var pedido1 = new Pedido
            {
                UsuarioId = usuarios[0].Id,
                FechaPedido = DateTime.Now.AddDays(-5),
                Estado = "Entregado",
                DireccionEnvio = "Calle Principal 123, Ciudad",
                Detalles = new List<DetallePedido>
            {
                new DetallePedido
                {
                    ProductoId = productos[0].Id,
                    Cantidad = 1,
                    PrecioUnitario = productos[0].Precio,
                    Subtotal = productos[0].Precio
                },
                new DetallePedido
                {
                    ProductoId = productos[1].Id,
                    Cantidad = 2,
                    PrecioUnitario = productos[1].Precio,
                    Subtotal = productos[1].Precio * 2
                }
            }
            };
            pedido1.Total = pedido1.Detalles.Sum(d => d.Subtotal);

            var pago1 = new Pago
            {
                Pedido = pedido1,
                MetodoPago = "Tarjeta de Crédito",
                EstadoPago = "Aprobado",
                FechaPago = DateTime.Now.AddDays(-5),
                NumeroTransaccion = "TRX-001"
            };
            pedido1.Pago = pago1;

            context.Pedidos.Add(pedido1);
            context.SaveChanges();

            Console.WriteLine("Base de datos inicializada con datos de prueba");
        }
    }
}
