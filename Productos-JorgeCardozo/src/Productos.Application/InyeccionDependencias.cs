using Microsoft.Extensions.DependencyInjection;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Productos.Comandos;
using Productos.Application.Productos.Consultas;

namespace Productos.Application;

public static class InyeccionDependencias
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<IEmisor, Emisor>();
        servicios.AddScoped<IManejadorComando<CrearProductoComando, ProductoRespuesta>, ManejadorCrearProducto>();
        servicios.AddScoped<IManejadorConsulta<BuscarProductosConsulta, IReadOnlyList<ProductoListadoRespuesta>>, ManejadorBuscarProductos>();
        servicios.AddSingleton(TimeProvider.System);
        return servicios;
    }
}
