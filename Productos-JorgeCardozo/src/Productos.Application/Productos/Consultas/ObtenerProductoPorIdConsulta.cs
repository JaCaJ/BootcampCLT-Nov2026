using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Productos.Comandos;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Consultas;

public sealed record ObtenerProductoPorIdConsulta(int Id) : IConsulta<ProductoListadoRespuesta>;

internal sealed class ManejadorObtenerProductoPorId(IRepositorioProductos repositorio)
    : IManejadorConsulta<ObtenerProductoPorIdConsulta, ProductoListadoRespuesta>
{
    public async Task<ProductoListadoRespuesta> Manejar(
        ObtenerProductoPorIdConsulta consulta, CancellationToken cancelacion)
    {
        var producto = await repositorio.ObtenerPorIdAsync(consulta.Id, cancelacion)
            ?? throw new ProductoNoEncontradoException(consulta.Id);

        return new ProductoListadoRespuesta(
            producto.Id, producto.Nombre, producto.Precio, producto.Stock,
            producto.StockMinimo, producto.CreadoEn, producto.ActualizadoEn);
    }
}
