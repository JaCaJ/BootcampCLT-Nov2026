using Microsoft.EntityFrameworkCore;
using Productos.Domain.Entidades;

namespace Productos.Infrastructure.Persistencia;

internal sealed class RepositorioProductos(ContextoProductos contexto) : IRepositorioProductos
{
    public void Agregar(Producto producto) => contexto.Productos.Add(producto);

    public async Task<bool> EliminarPorIdAsync(int id, CancellationToken cancelacion = default)
    {
        var filasEliminadas = await contexto.Productos
            .Where(producto => producto.Id == id)
            .ExecuteDeleteAsync(cancelacion);
        return filasEliminadas == 1;
    }

    public async Task<IReadOnlyList<Producto>> BuscarAsync(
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

        return await consulta.OrderBy(producto => producto.Id).ToListAsync(cancelacion);
    }

    public Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken cancelacion = default)
        => contexto.Productos.SingleOrDefaultAsync(producto => producto.Id == id, cancelacion);

    public Task<bool> ExisteNombreAsync(
        string nombre, int? idExcluido = null, CancellationToken cancelacion = default)
    {
        var patron = nombre.Trim()
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return contexto.Productos.AnyAsync(producto =>
            (!idExcluido.HasValue || producto.Id != idExcluido.Value)
            && EF.Functions.ILike(producto.Nombre, patron, "\\"), cancelacion);
    }
}
