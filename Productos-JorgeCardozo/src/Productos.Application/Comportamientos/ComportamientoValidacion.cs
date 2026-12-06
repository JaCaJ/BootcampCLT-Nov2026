using FluentValidation;
using Productos.Application.Abstracciones.Mensajeria;

namespace Productos.Application.Comportamientos;

internal sealed class ComportamientoValidacion<TMensaje, TRespuesta>(
    IEnumerable<IValidator<TMensaje>> validadores) : IComportamiento<TMensaje, TRespuesta>
    where TMensaje : IMensaje<TRespuesta>
{
    public async Task<TRespuesta> Manejar(
        TMensaje mensaje, Func<Task<TRespuesta>> siguiente, CancellationToken cancelacion)
    {
        var resultados = await Task.WhenAll(validadores.Select(
            validador => validador.ValidateAsync(mensaje, cancelacion)));
        var errores = resultados.SelectMany(resultado => resultado.Errors).ToList();

        if (errores.Count > 0)
            throw new ValidationException(errores);

        return await siguiente();
    }
}
