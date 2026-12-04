using Productos.Application.Abstracciones.Mensajeria;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Comandos;

public sealed record EliminarProductoComando(int Id) : IComando<int>;

internal sealed class ManejadorEliminarProducto(IRepositorioProductos repositorio)
    : IManejadorComando<EliminarProductoComando, int>
{
    public async Task<int> Manejar(EliminarProductoComando comando, CancellationToken cancelacion)
    {
        if (!await repositorio.EliminarPorIdAsync(comando.Id, cancelacion))
            throw new ProductoNoEncontradoException(comando.Id);

        return comando.Id;
    }
}
