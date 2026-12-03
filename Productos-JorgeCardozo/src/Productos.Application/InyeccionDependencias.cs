using Microsoft.Extensions.DependencyInjection;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Productos.Comandos;

namespace Productos.Application;

public static class InyeccionDependencias
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<IEmisor, Emisor>();
        servicios.AddScoped<IManejadorComando<CrearProductoComando, ProductoRespuesta>, ManejadorCrearProducto>();
        servicios.AddSingleton(TimeProvider.System);
        return servicios;
    }
}
