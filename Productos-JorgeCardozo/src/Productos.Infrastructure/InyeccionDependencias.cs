using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Productos.Domain.Entidades;
using Productos.Infrastructure.Persistencia;

namespace Productos.Infrastructure;

public static class InyeccionDependencias
{
    public static IServiceCollection AgregarInfraestructura(
        this IServiceCollection servicios, IConfiguration configuracion)
    {
        var cadenaConexion = configuracion.GetConnectionString("Productos");
        if (string.IsNullOrWhiteSpace(cadenaConexion))
            throw new InvalidOperationException("Falta ConnectionStrings:Productos.");

        servicios.AddDbContext<ContextoProductos>(opciones => opciones.UseNpgsql(cadenaConexion));
        servicios.AddScoped<IRepositorioProductos, RepositorioProductos>();
        servicios.AddScoped<IUnidadDeTrabajo>(proveedor => proveedor.GetRequiredService<ContextoProductos>());
        return servicios;
    }
}
