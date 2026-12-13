using Microsoft.Extensions.Logging;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Domain;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Comandos;

public sealed record CrearProductoComando(string? Nombre, long? Precio, int? Stock, int? StockMinimo)
    : IComando<ProductoRespuesta>;

public sealed record ProductoRespuesta(
    int Id, string Nombre, long Precio, int Stock, int StockMinimo, DateTime CreadoEn, DateTime? ActualizadoEn,
    string? Advertencia)
{
    public static ProductoRespuesta DesdeProducto(Producto producto)
    {
        var advertencia = producto.Stock switch
        {
            0 => "El producto está agotado.",
            var unidades when unidades <= producto.StockMinimo =>
                $"El producto se está agotando: quedan {unidades} unidades (mínimo del producto: {producto.StockMinimo}).",
            _ => null
        };

        return new ProductoRespuesta(
            producto.Id, producto.Nombre, producto.Precio, producto.Stock, producto.StockMinimo,
            producto.CreadoEn, producto.ActualizadoEn, advertencia);
    }
}

internal sealed class ManejadorCrearProducto(
    IRepositorioProductos repositorio,
    IUnidadDeTrabajo unidadDeTrabajo,
    TimeProvider reloj,
    ILogger<ManejadorCrearProducto> registro) : IManejadorComando<CrearProductoComando, ProductoRespuesta>
{
    public async Task<ProductoRespuesta> Manejar(
        CrearProductoComando comando, CancellationToken cancelacion)
    {
        var producto = Producto.Crear(
            comando.Nombre, comando.Precio, comando.Stock, comando.StockMinimo,
            reloj.GetUtcNow().UtcDateTime);
        if (await repositorio.ExisteNombreAsync(producto.Nombre, cancelacion: cancelacion))
            throw new ExcepcionDominio("Ya existe un producto con ese nombre.");

        repositorio.Agregar(producto);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);
        registro.LogInformation("Producto creado {ProductId} {ProductName} (stock {Stock}, precio {Price})",
            producto.Id, producto.Nombre, producto.Stock, producto.Precio);

        return ProductoRespuesta.DesdeProducto(producto);
    }
}
