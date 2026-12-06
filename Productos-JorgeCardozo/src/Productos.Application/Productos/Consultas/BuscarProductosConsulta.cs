using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Abstracciones.Datos;

namespace Productos.Application.Productos.Consultas;

public sealed record BuscarProductosConsulta(string? Search)
    : IConsulta<IReadOnlyList<ProductoListadoRespuesta>>;

internal sealed class ManejadorBuscarProductos(IAlmacenLecturaProductos almacenLectura)
    : IManejadorConsulta<BuscarProductosConsulta, IReadOnlyList<ProductoListadoRespuesta>>
{
    public Task<IReadOnlyList<ProductoListadoRespuesta>> Manejar(
        BuscarProductosConsulta consulta, CancellationToken cancelacion)
        => almacenLectura.BuscarAsync(consulta.Search, cancelacion);
}
