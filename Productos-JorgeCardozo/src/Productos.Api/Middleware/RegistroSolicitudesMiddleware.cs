using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Serilog.Context;

namespace Productos.Api.Middleware;

internal sealed class RegistroSolicitudesMiddleware(
    RequestDelegate siguiente, ILogger<RegistroSolicitudesMiddleware> registro)
{
    private const string CabeceraCorrelacion = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext contexto)
    {
        var solicitud = contexto.Request;
        var cabecerasCorrelacion = solicitud.Headers[CabeceraCorrelacion];
        var idRecibido = cabecerasCorrelacion.Count == 1 ? cabecerasCorrelacion[0] : null;
        var correlacion = !string.IsNullOrWhiteSpace(idRecibido) && idRecibido.Length <= 64
            ? idRecibido
            : Activity.Current?.TraceId.ToString() ?? contexto.TraceIdentifier;

        // El manejador de excepciones puede limpiar las cabeceras antes de escribir la respuesta.
        contexto.Response.OnStarting(() =>
        {
            contexto.Response.Headers[CabeceraCorrelacion] = correlacion;
            return Task.CompletedTask;
        });

        using var alcanceCorrelacion = LogContext.PushProperty("CorrelationId", correlacion);
        using var alcanceHost = LogContext.PushProperty("RequestHost", solicitud.Host.Value);
        using var alcanceIp = LogContext.PushProperty("ClientIp", contexto.Connection.RemoteIpAddress?.ToString());
        using var alcanceAgente = LogContext.PushProperty("UserAgent", solicitud.Headers.UserAgent.ToString());

        var endpoint = contexto.GetEndpoint()?.DisplayName;
        var inicio = Stopwatch.GetTimestamp();
        registro.LogDebug("Inicio {RequestMethod} {RequestPath}", solicitud.Method, solicitud.Path.Value);
        try
        {
            await siguiente(contexto);
        }
        catch (Exception excepcion)
        {
            var estado = contexto.Response.HasStarted
                ? contexto.Response.StatusCode
                : StatusCodes.Status500InternalServerError;
            Registrar(LogLevel.Error, estado, excepcion);
            throw;
        }

        var estadoFinal = contexto.Response.StatusCode;
        var nivel = estadoFinal switch
        {
            >= 500 => LogLevel.Error,
            >= 400 => LogLevel.Warning,
            _ when solicitud.Path.StartsWithSegments("/scalar") || solicitud.Path.StartsWithSegments("/openapi")
                => LogLevel.Debug,
            _ => LogLevel.Information
        };
        Registrar(nivel, estadoFinal, contexto.Features.Get<IExceptionHandlerFeature>()?.Error);

        void Registrar(LogLevel nivelSolicitud, int estado, Exception? excepcion)
        {
            using var alcanceEndpoint = LogContext.PushProperty("Endpoint", endpoint);
            using var alcanceError = LogContext.PushProperty("ExceptionType", excepcion?.GetType().Name);
            registro.Log(nivelSolicitud, nivelSolicitud == LogLevel.Error ? excepcion : null,
                "HTTP {RequestMethod} {RequestPath} respondió {StatusCode} en {ElapsedMs:0.0} ms",
                solicitud.Method, solicitud.Path.Value, estado, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
        }
    }
}
