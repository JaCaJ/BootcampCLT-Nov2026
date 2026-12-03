using Microsoft.Extensions.DependencyInjection;

namespace Productos.Application.Abstracciones.Mensajeria;

internal sealed class Emisor(IServiceProvider servicios) : IEmisor
{
    public Task<TRespuesta> Enviar<TComando, TRespuesta>(
        TComando comando, CancellationToken cancelacion = default)
        where TComando : IComando<TRespuesta>
        => servicios.GetRequiredService<IManejadorComando<TComando, TRespuesta>>()
            .Manejar(comando, cancelacion);
}
