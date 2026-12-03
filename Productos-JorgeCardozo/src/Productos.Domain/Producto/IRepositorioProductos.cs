namespace Productos.Domain.Entidades;

public interface IRepositorioProductos
{
    void Agregar(Producto producto);
    Task<IReadOnlyList<Producto>> BuscarAsync(string? nombre, CancellationToken cancelacion = default);
    Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken cancelacion = default);
    Task<bool> ExisteNombreAsync(string nombre, int? idExcluido = null, CancellationToken cancelacion = default);
}

public interface IUnidadDeTrabajo
{
    Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default);
}
