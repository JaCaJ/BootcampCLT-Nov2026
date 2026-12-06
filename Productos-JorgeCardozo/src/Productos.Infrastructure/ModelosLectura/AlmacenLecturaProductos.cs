using Microsoft.EntityFrameworkCore;
using Productos.Application.Abstracciones.Datos;
using Productos.Application.Productos.Consultas;
using Productos.Infrastructure.Persistencia;

namespace Productos.Infrastructure.ModelosLectura;

internal sealed class AlmacenLecturaProductos(ContextoProductos contexto) : IAlmacenLecturaProductos
{
    public async Task<IReadOnlyList<ProductoListadoRespuesta>> BuscarAsync(
        string? nombre, CancellationToken cancelacion = default)
    {
        var consulta = contexto.Productos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var termino = nombre.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
            consulta = consulta.Where(producto =>
                EF.Functions.ILike(producto.Nombre, $"%{termino}%", "\\"));
        }

        return await consulta.OrderBy(producto => producto.Id)
            .Select(producto => new ProductoListadoRespuesta(
                producto.Id, producto.Nombre, producto.Precio, producto.Stock,
                producto.StockMinimo, producto.CreadoEn, producto.ActualizadoEn))
            .ToListAsync(cancelacion);
    }

    public Task<ProductoListadoRespuesta?> ObtenerPorIdAsync(
        int id, CancellationToken cancelacion = default)
        => contexto.Productos.AsNoTracking()
            .Where(producto => producto.Id == id)
            .Select(producto => new ProductoListadoRespuesta(
                producto.Id, producto.Nombre, producto.Precio, producto.Stock,
                producto.StockMinimo, producto.CreadoEn, producto.ActualizadoEn))
            .SingleOrDefaultAsync(cancelacion);
}
