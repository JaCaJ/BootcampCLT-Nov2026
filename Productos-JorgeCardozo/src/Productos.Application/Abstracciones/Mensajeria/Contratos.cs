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

public interface IManejadorComando<in TComando, TRespuesta>
    where TComando : IComando<TRespuesta>
{
    Task<TRespuesta> Manejar(TComando comando, CancellationToken cancelacion);
}

public interface IManejadorConsulta<in TConsulta, TRespuesta>
    where TConsulta : IConsulta<TRespuesta>
{
    Task<TRespuesta> Manejar(TConsulta consulta, CancellationToken cancelacion);
}

public interface IEmisor
{
    Task<TRespuesta> Enviar<TComando, TRespuesta>(TComando comando, CancellationToken cancelacion = default)
        where TComando : IComando<TRespuesta>;

    Task<TRespuesta> Consultar<TConsulta, TRespuesta>(TConsulta consulta, CancellationToken cancelacion = default)
        where TConsulta : IConsulta<TRespuesta>;
}
