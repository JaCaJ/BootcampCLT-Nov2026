namespace Productos.Domain.Entidades;

public interface IRepositorioProductos
{
    void Agregar(Producto producto);
    void Eliminar(Producto producto);
    Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken cancelacion = default);
    Task<bool> ExisteNombreAsync(string nombre, int? idExcluido = null, CancellationToken cancelacion = default);
}

public interface IUnidadDeTrabajo
{
    Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default);
}
