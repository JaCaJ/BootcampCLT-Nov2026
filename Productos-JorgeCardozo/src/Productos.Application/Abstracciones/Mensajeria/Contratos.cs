namespace Productos.Application.Abstracciones.Mensajeria;

public interface IComando<TRespuesta> { }

public interface IConsulta<TRespuesta> { }

public interface IManejadorComando<in TComando, TRespuesta>
    where TComando : IComando<TRespuesta>
{
    Task<TRespuesta> Manejar(TComando comando, CancellationToken cancelacion);
}

public interface IEmisor
{
    Task<TRespuesta> Enviar<TComando, TRespuesta>(TComando comando, CancellationToken cancelacion = default)
        where TComando : IComando<TRespuesta>;
}
