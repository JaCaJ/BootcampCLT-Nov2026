using Microsoft.EntityFrameworkCore;
using Npgsql;
using Productos.Domain;
using Productos.Domain.Entidades;

namespace Productos.Infrastructure.Persistencia;

public sealed class ContextoProductos(DbContextOptions<ContextoProductos> opciones)
    : DbContext(opciones), IUnidadDeTrabajo
{
    public DbSet<Producto> Productos => Set<Producto>();

    public async Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default)
    {
        try
        {
            return await SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateException excepcion) when (
            excepcion.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "ux_productos_nombre_ci"
            })
        {
            throw new ExcepcionDominio("Ya existe un producto con ese nombre.", excepcion);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelo)
        => modelo.ApplyConfigurationsFromAssembly(typeof(ContextoProductos).Assembly);
}
