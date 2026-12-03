using Microsoft.EntityFrameworkCore;
using Productos.Domain.Entidades;

namespace Productos.Infrastructure.Persistencia;

public sealed class ContextoProductos(DbContextOptions<ContextoProductos> opciones)
    : DbContext(opciones), IUnidadDeTrabajo
{
    public DbSet<Producto> Productos => Set<Producto>();

    public Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default)
        => SaveChangesAsync(cancelacion);

    protected override void OnModelCreating(ModelBuilder modelo)
        => modelo.ApplyConfigurationsFromAssembly(typeof(ContextoProductos).Assembly);
}
