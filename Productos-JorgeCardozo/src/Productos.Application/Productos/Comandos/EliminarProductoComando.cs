using Microsoft.Extensions.Logging;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Comandos;

public sealed record EliminarProductoComando(int Id) : IComando<int>;

internal sealed class ManejadorEliminarProducto(
    IRepositorioProductos repositorio,
    IUnidadDeTrabajo unidadDeTrabajo,
    ILogger<ManejadorEliminarProducto> registro)
    : IManejadorComando<EliminarProductoComando, int>
{
    public async Task<int> Manejar(EliminarProductoComando comando, CancellationToken cancelacion)
    {
        var producto = await repositorio.ObtenerPorIdAsync(comando.Id, cancelacion)
            ?? throw new ProductoNoEncontradoException(comando.Id);

        repositorio.Eliminar(producto);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);
        registro.LogInformation("Producto eliminado {ProductId} {ProductName}", producto.Id, producto.Nombre);

        return comando.Id;
    }
}
