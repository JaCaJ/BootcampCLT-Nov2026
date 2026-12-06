namespace Productos.Application.Abstracciones.Mensajeria;

public interface IMensaje<TRespuesta> { }

public interface IComando<TRespuesta> : IMensaje<TRespuesta> { }

public interface IConsulta<TRespuesta> : IMensaje<TRespuesta> { }

public interface IComportamiento<TMensaje, TRespuesta>
    where TMensaje : IMensaje<TRespuesta>
{
    Task<TRespuesta> Manejar(
        TMensaje mensaje, Func<Task<TRespuesta>> siguiente, CancellationToken cancelacion);
}

public interface IManejadorMensaje<in TMensaje, TRespuesta>
    where TMensaje : IMensaje<TRespuesta>
{
    Task<TRespuesta> Manejar(TMensaje mensaje, CancellationToken cancelacion);
}

public interface IManejadorComando<in TComando, TRespuesta> : IManejadorMensaje<TComando, TRespuesta>
    where TComando : IComando<TRespuesta>
{ }

public interface IManejadorConsulta<in TConsulta, TRespuesta> : IManejadorMensaje<TConsulta, TRespuesta>
    where TConsulta : IConsulta<TRespuesta>
{ }

public interface IEmisor
{
    Task<TRespuesta> Enviar<TRespuesta>(IMensaje<TRespuesta> mensaje, CancellationToken cancelacion = default);
}
