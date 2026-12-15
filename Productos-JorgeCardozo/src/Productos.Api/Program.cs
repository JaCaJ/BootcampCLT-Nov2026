using Productos.Api.Logging;
using Productos.Api.ManejoErrores;
using Productos.Api.Middleware;
using Productos.Api.Rutas;
using Productos.Application;
using Productos.Infrastructure;
using Productos.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = ConfiguracionSerilog.CrearLoggerDeArranque();

try
{
    var configurador = WebApplication.CreateBuilder(args);
    configurador.Host.UseSerilog((contexto, _, registro) =>
        ConfiguracionSerilog.Configurar(registro, contexto.Configuration, contexto.HostingEnvironment));

    configurador.Services.AddOpenApi();
    configurador.Services.AddProblemDetails();
    configurador.Services.Configure<RouteHandlerOptions>(opciones => opciones.ThrowOnBadRequest = true);
    configurador.Services.AddExceptionHandler<ManejadorErroresSolicitud>();
    configurador.Services.AgregarAplicacion();
    configurador.Services.AgregarInfraestructura(configurador.Configuration);

    var aplicacion = configurador.Build();
    var exigirMigraciones = aplicacion.Configuration.GetValue<bool>("Database:RequireMigrationsOnStartup");

    try
    {
        await using var alcance = aplicacion.Services.CreateAsyncScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<ContextoProductos>();
        await contexto.Database.CreateExecutionStrategy().ExecuteAsync(
            () => contexto.Database.MigrateAsync());
    }
    catch (Exception excepcion) when (!exigirMigraciones
        && (excepcion is RetryLimitExceededException
            || excepcion is NpgsqlException errorPostgres
                && (errorPostgres is not PostgresException || errorPostgres.IsTransient)))
    {
        aplicacion.Logger.LogWarning(excepcion,
            "PostgreSQL no está disponible al iniciar. La API devolverá 503 hasta recuperar la conexión.");
    }

    // El registro HTTP lee el estado y la excepción después del manejador.
    aplicacion.UseMiddleware<RegistroSolicitudesMiddleware>();
    aplicacion.UseExceptionHandler(new ExceptionHandlerOptions
    {
        SuppressDiagnosticsCallback = _ => true
    });
    aplicacion.UseStatusCodePages();

    if (aplicacion.Environment.IsDevelopment())
    {
        aplicacion.MapOpenApi();
        aplicacion.MapScalarApiReference();
    }

    aplicacion.MapearRutasProductos();

    Log.Information("Iniciando la API de Productos");
    await aplicacion.RunAsync();
    return 0;
}
catch (Exception excepcion) when (excepcion is not HostAbortedException)
{
    Log.Fatal(excepcion, "La API de Productos terminó inesperadamente");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}
