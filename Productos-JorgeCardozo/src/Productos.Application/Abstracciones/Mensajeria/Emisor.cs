using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;

namespace Productos.Application.Abstracciones.Mensajeria;

internal sealed class Emisor(IServiceProvider servicios) : IEmisor
{
    private static readonly ConcurrentDictionary<(Type Mensaje, Type Respuesta), object> Envoltorios = new();

    public Task<TRespuesta> Enviar<TRespuesta>(
        IMensaje<TRespuesta> mensaje, CancellationToken cancelacion = default)
    {
        ArgumentNullException.ThrowIfNull(mensaje);

        var envoltorio = (Envoltorio<TRespuesta>)Envoltorios.GetOrAdd(
            (mensaje.GetType(), typeof(TRespuesta)),
            clave => Activator.CreateInstance(
                typeof(EnvoltorioConcreto<,>).MakeGenericType(clave.Mensaje, clave.Respuesta),
                nonPublic: true)!);

        return envoltorio.Ejecutar(mensaje, servicios, cancelacion);
    }

    private abstract class Envoltorio<TRespuesta>
    {
        public abstract Task<TRespuesta> Ejecutar(
            IMensaje<TRespuesta> mensaje, IServiceProvider proveedor, CancellationToken cancelacion);
    }

    private sealed class EnvoltorioConcreto<TMensaje, TRespuesta> : Envoltorio<TRespuesta>
        where TMensaje : IMensaje<TRespuesta>
    {
        public override Task<TRespuesta> Ejecutar(
            IMensaje<TRespuesta> mensaje, IServiceProvider proveedor, CancellationToken cancelacion)
        {
            var mensajeTipado = (TMensaje)mensaje;
            Func<Task<TRespuesta>> siguiente = () => proveedor
                .GetRequiredService<IManejadorMensaje<TMensaje, TRespuesta>>()
                .Manejar(mensajeTipado, cancelacion);

            foreach (var comportamiento in proveedor.GetServices<IComportamiento<TMensaje, TRespuesta>>().Reverse())
            {
                var proximo = siguiente;
                siguiente = () => comportamiento.Manejar(mensajeTipado, proximo, cancelacion);
            }

            return siguiente();
        }
    }
}
