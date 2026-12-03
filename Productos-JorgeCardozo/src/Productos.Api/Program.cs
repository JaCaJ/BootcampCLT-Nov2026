using Productos.Api.Rutas;
using Productos.Api.ManejoErrores;
using Productos.Application;
using Productos.Infrastructure;
using Productos.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Scalar.AspNetCore;

var configurador = WebApplication.CreateBuilder(args);

configurador.Services.AddOpenApi();
configurador.Services.AddProblemDetails();
configurador.Services.AddExceptionHandler<ManejadorErroresSolicitud>();
configurador.Services.AgregarAplicacion();
configurador.Services.AgregarInfraestructura(configurador.Configuration);

var aplicacion = configurador.Build();

try
{
    await using var alcance = aplicacion.Services.CreateAsyncScope();
    var contexto = alcance.ServiceProvider.GetRequiredService<ContextoProductos>();
    await contexto.Database.CreateExecutionStrategy().ExecuteAsync(
        () => contexto.Database.MigrateAsync());
}
catch (Exception excepcion) when (
    excepcion is RetryLimitExceededException
    || excepcion is NpgsqlException errorPostgres
        && (errorPostgres is not PostgresException || errorPostgres.IsTransient))
{
    aplicacion.Logger.LogWarning(excepcion, "PostgreSQL no está disponible al iniciar; la API devolverá 503 hasta recuperar la conexión.");
}

aplicacion.UseExceptionHandler();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.MapOpenApi();
    aplicacion.MapScalarApiReference();
}

aplicacion.MapearRutasProductos();

aplicacion.Run();
