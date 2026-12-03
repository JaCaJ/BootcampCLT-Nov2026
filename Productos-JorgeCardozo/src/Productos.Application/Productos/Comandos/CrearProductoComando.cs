using Productos.Application.Abstracciones.Mensajeria;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Comandos;

public sealed record CrearProductoComando(string? Nombre, long? Precio, int? Stock)
    : IComando<ProductoRespuesta>;

public sealed record ProductoRespuesta(
    int Id, string Nombre, long Precio, int Stock, DateTime CreadoEn, DateTime? ActualizadoEn);

internal sealed class ManejadorCrearProducto(
    IRepositorioProductos repositorio,
    IUnidadDeTrabajo unidadDeTrabajo,
    TimeProvider reloj) : IManejadorComando<CrearProductoComando, ProductoRespuesta>
{
    public async Task<ProductoRespuesta> Manejar(
        CrearProductoComando comando, CancellationToken cancelacion)
    {
        var producto = Producto.Crear(
            comando.Nombre, comando.Precio, comando.Stock, reloj.GetUtcNow().UtcDateTime);
        repositorio.Agregar(producto);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        return new ProductoRespuesta(
            producto.Id, producto.Nombre, producto.Precio, producto.Stock,
            producto.CreadoEn, producto.ActualizadoEn);
    }
}
