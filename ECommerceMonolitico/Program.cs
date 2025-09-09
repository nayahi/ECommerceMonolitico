using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Threading.RateLimiting;
using ECommerceMonolitico.Data;
using ECommerceMonolitico.Servicios;
using ECommerceMonolitico.Utilitarios;
using ECommerceMonolitico.Utilitarios.Health;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);



// Configuración de servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ECommerce Monolítico",
        Version = "v1",
        Description = "ECommerce Monolítico con pruebas de rendimiento degradado",
        Contact = new OpenApiContact
        {
            Name = "Equipo de ECommerce Monolítico",
            Email = "soporte@ECommerceMonolítico.com"
        }
    });
});

// Entity Framework
builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servicios de negocio (todo acoplado)
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IInventarioService, InventarioService>();


builder.Services.AddSingleton<SharedSystemState>();
builder.Services.AddSingleton<DatabaseConnectionPool>();
builder.Services.AddScoped<IPagoService, PagoService>();


// Configuración para simular problemas de rendimiento
builder.Services.AddSingleton<PerformanceSimulator>();

// Configurar Kestrel para limitar recursos (simular servidor con recursos limitados)
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxConcurrentConnections = 100;
    serverOptions.Limits.MaxConcurrentUpgradedConnections = 100;
    serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);
});

//////////////////////////////////////////
// ========================================
//// 1. CORS
//// ========================================
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowSpecificOrigins", policy =>
//    {
//        policy.WithOrigins("http://localhost:3000", "https://localhost:3001") // React/Angular frontends
//              .AllowAnyMethod()
//              .AllowAnyHeader()
//              .AllowCredentials();
//    });
//});


//// Caching
//builder.Services.AddMemoryCache();
//builder.Services.AddResponseCaching();

//// Update the Health Checks configuration
////builder.Services.AddHealthChecks()
////    .AddDbContextCheck<TheaterBookingDbContext>(name: "Database Health Check"); // Ensure the method is correctly used

//// Rate Limiting
//builder.Services.AddRateLimiter(options =>
//{
//    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
//        RateLimitPartition.GetFixedWindowLimiter(
//            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
//            factory: partition => new FixedWindowRateLimiterOptions
//            {
//                AutoReplenishment = true,
//                PermitLimit = 100,
//                Window = TimeSpan.FromMinutes(1)
//            }));
//});
//////////////////////////////////////////

var app = builder.Build();

// Usar el middleware mejorado para generar lentitud en todas las operaciones, no solo busqueda
app.UseMiddleware<PerformanceMiddleware>();
app.UseMiddleware<HealthCheckMiddleware>(); //CHECK

// Middleware para logging de rendimiento, solo afecta consultas de busqueda
//app.Use(async (context, next) =>
//{
//    var sw = Stopwatch.StartNew();
//    await next();
//    sw.Stop();

//    if (sw.ElapsedMilliseconds > 500)
//    {
//        Console.WriteLine($"[ADVERTENCIA] Solicitud lenta: {context.Request.Path} - {sw.ElapsedMilliseconds}ms");
//    }
//});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Inicializar base de datos con datos de prueba
//Optimizado
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();
    try
    {
        context.Database.EnsureCreated();
        DataSeeder.Seed(context);
        Console.WriteLine("✅ Base de datos inicializada correctamente");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error inicializando base de datos: {ex.Message}");
    }
}
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();
//    context.Database.EnsureCreated();
//    DataSeeder.Seed(context);
//}

Console.WriteLine("🚀 Sistema Monolítico E-Commerce iniciado");
Console.WriteLine("📍 Swagger disponible en: https://localhost:7001/swagger");
Console.WriteLine("⚠️  Este es un sistema MONOLÍTICO - todos los componentes comparten recursos");

app.Run();



//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();
