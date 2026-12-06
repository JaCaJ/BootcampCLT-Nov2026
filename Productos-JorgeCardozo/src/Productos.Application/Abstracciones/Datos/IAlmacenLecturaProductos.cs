using Productos.Application.Productos.Consultas;

namespace Productos.Application.Abstracciones.Datos;

public interface IAlmacenLecturaProductos
{
    Task<IReadOnlyList<ProductoListadoRespuesta>> BuscarAsync(
        string? nombre, CancellationToken cancelacion = default);

    Task<ProductoListadoRespuesta?> ObtenerPorIdAsync(
        int id, CancellationToken cancelacion = default);
}
