using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Productos.Application.Abstracciones.Mensajeria;

namespace Productos.Application.Comportamientos;

internal sealed class ComportamientoRegistro<TMensaje, TRespuesta>(
    ILogger<ComportamientoRegistro<TMensaje, TRespuesta>> registro)
    : IComportamiento<TMensaje, TRespuesta>
    where TMensaje : IMensaje<TRespuesta>
{
    public async Task<TRespuesta> Manejar(
        TMensaje mensaje, Func<Task<TRespuesta>> siguiente, CancellationToken cancelacion)
    {
        var nombreMensaje = typeof(TMensaje).Name;
        var inicio = Stopwatch.GetTimestamp();
        registro.LogDebug("Ejecutando {Mensaje}", nombreMensaje);

        try
        {
            var respuesta = await siguiente();
            registro.LogDebug("{Mensaje} completado en {ElapsedMs:0.0} ms",
                nombreMensaje, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            return respuesta;
        }
        catch (Exception excepcion)
        {
            registro.LogDebug("{Mensaje} falló en {ElapsedMs:0.0} ms ({ExceptionType})",
                nombreMensaje, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds, excepcion.GetType().Name);
            throw;
        }
    }
}
