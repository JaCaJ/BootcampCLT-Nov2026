using Productos.Api.Rutas;
using Productos.Api.ManejoErrores;
using Productos.Application;
using Productos.Infrastructure;
using Productos.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var configurador = WebApplication.CreateBuilder(args);

configurador.Services.AddOpenApi();
configurador.Services.AddProblemDetails();
configurador.Services.AddExceptionHandler<ManejadorErroresSolicitud>();
configurador.Services.AgregarAplicacion();
configurador.Services.AgregarInfraestructura(configurador.Configuration);

var aplicacion = configurador.Build();

await using (var alcance = aplicacion.Services.CreateAsyncScope())
{
    var contexto = alcance.ServiceProvider.GetRequiredService<ContextoProductos>();
    await contexto.Database.MigrateAsync();
}

aplicacion.UseExceptionHandler();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.MapOpenApi();
    aplicacion.MapScalarApiReference();
}

aplicacion.MapearRutasProductos();

aplicacion.Run();
