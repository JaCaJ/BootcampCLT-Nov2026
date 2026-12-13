using Microsoft.Extensions.Logging;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Domain;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Comandos;

public sealed record ActualizarProductoComando(
    int Id, string? Nombre, long? Precio, int? Stock, int? StockMinimo, bool EsParcial = false)
    : IComando<ProductoRespuesta>;

public sealed class ProductoNoEncontradoException(int id)
    : Exception($"No existe un producto con id {id}.");

internal sealed class ManejadorActualizarProducto(
    IRepositorioProductos repositorio,
    IUnidadDeTrabajo unidadDeTrabajo,
    ILogger<ManejadorActualizarProducto> registro)
    : IManejadorComando<ActualizarProductoComando, ProductoRespuesta>
{
    public async Task<ProductoRespuesta> Manejar(
        ActualizarProductoComando comando, CancellationToken cancelacion)
    {
        var producto = await repositorio.ObtenerPorIdAsync(comando.Id, cancelacion)
            ?? throw new ProductoNoEncontradoException(comando.Id);

        if (comando.Nombre is not null && await repositorio.ExisteNombreAsync(comando.Nombre, comando.Id, cancelacion))
            throw new ExcepcionDominio("Ya existe un producto con ese nombre.");

        producto.Actualizar(
            comando.Nombre ?? producto.Nombre,
            comando.Precio ?? producto.Precio,
            comando.Stock ?? producto.Stock,
            comando.StockMinimo ?? producto.StockMinimo);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        if (comando.EsParcial)
            registro.LogInformation("Producto modificado parcialmente {ProductId} {ProductName}", producto.Id, producto.Nombre);
        else
            registro.LogInformation("Producto actualizado {ProductId} {ProductName}", producto.Id, producto.Nombre);

        return ProductoRespuesta.DesdeProducto(producto);
    }
}
