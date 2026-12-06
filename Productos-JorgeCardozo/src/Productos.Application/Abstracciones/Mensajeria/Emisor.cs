using Microsoft.Extensions.DependencyInjection;

namespace Productos.Application.Abstracciones.Mensajeria;

internal sealed class Emisor(IServiceProvider servicios) : IEmisor
{
    public Task<TRespuesta> Enviar<TComando, TRespuesta>(
        TComando comando, CancellationToken cancelacion = default)
        where TComando : IComando<TRespuesta>
        => Ejecutar<TComando, TRespuesta>(comando,
            () => servicios.GetRequiredService<IManejadorComando<TComando, TRespuesta>>()
                .Manejar(comando, cancelacion), cancelacion);

    public Task<TRespuesta> Consultar<TConsulta, TRespuesta>(
        TConsulta consulta, CancellationToken cancelacion = default)
        where TConsulta : IConsulta<TRespuesta>
        => Ejecutar<TConsulta, TRespuesta>(consulta,
            () => servicios.GetRequiredService<IManejadorConsulta<TConsulta, TRespuesta>>()
                .Manejar(consulta, cancelacion), cancelacion);

    private Task<TRespuesta> Ejecutar<TMensaje, TRespuesta>(
        TMensaje mensaje, Func<Task<TRespuesta>> manejador, CancellationToken cancelacion)
        where TMensaje : IMensaje<TRespuesta>
    {
        Func<Task<TRespuesta>> siguiente = manejador;

        foreach (var comportamiento in servicios.GetServices<IComportamiento<TMensaje, TRespuesta>>().Reverse())
        {
            var proximo = siguiente;
            siguiente = () => comportamiento.Manejar(mensaje, proximo, cancelacion);
        }

        return siguiente();
    }
}
