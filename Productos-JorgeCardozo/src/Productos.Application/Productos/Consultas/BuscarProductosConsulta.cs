using Productos.Application.Abstracciones.Mensajeria;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Consultas;

public sealed record BuscarProductosConsulta(string? Search)
    : IConsulta<IReadOnlyList<ProductoListadoRespuesta>>;

public sealed record ProductoListadoRespuesta(
    int Id, string Nombre, long Precio, int Stock, int StockMinimo,
    DateTime CreadoEn, DateTime? ActualizadoEn);

internal sealed class ManejadorBuscarProductos(IRepositorioProductos repositorio)
    : IManejadorConsulta<BuscarProductosConsulta, IReadOnlyList<ProductoListadoRespuesta>>
{
    public async Task<IReadOnlyList<ProductoListadoRespuesta>> Manejar(
        BuscarProductosConsulta consulta, CancellationToken cancelacion)
    {
        var productos = await repositorio.BuscarAsync(consulta.Search, cancelacion);
        return productos.Select(producto => new ProductoListadoRespuesta(
            producto.Id, producto.Nombre, producto.Precio, producto.Stock,
            producto.StockMinimo, producto.CreadoEn, producto.ActualizadoEn)).ToList();
    }
}
