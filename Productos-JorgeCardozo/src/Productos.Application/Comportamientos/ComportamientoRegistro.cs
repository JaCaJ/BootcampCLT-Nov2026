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
        var inicio = Stopwatch.GetTimestamp();

        try
        {
            var respuesta = await siguiente();
            registro.LogInformation("{Mensaje} completado en {DuracionMs:N1} ms",
                typeof(TMensaje).Name, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            return respuesta;
        }
        catch (Exception excepcion)
        {
            registro.LogWarning(excepcion, "{Mensaje} falló en {DuracionMs:N1} ms",
                typeof(TMensaje).Name, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            throw;
        }
    }
}
