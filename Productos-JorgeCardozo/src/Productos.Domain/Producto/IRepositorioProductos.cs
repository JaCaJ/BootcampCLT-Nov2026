namespace Productos.Domain.Entidades;

public interface IRepositorioProductos
{
    void Agregar(Producto producto);
}

public interface IUnidadDeTrabajo
{
    Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default);
}
