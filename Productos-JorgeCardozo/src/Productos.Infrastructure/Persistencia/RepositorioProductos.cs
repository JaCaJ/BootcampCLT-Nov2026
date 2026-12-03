using Productos.Domain.Entidades;

namespace Productos.Infrastructure.Persistencia;

internal sealed class RepositorioProductos(ContextoProductos contexto) : IRepositorioProductos
{
    public void Agregar(Producto producto) => contexto.Productos.Add(producto);
}
