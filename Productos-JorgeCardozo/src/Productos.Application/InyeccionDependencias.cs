using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Comportamientos;
using Productos.Application.Productos.Comandos;
using Productos.Application.Productos.Consultas;

namespace Productos.Application;

public static class InyeccionDependencias
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<IEmisor, Emisor>();
        servicios.AddScoped(typeof(IComportamiento<,>), typeof(ComportamientoRegistro<,>));
        servicios.AddScoped(typeof(IComportamiento<,>), typeof(ComportamientoValidacion<,>));
        servicios.AddScoped<IValidator<CrearProductoComando>, CrearProductoComandoValidador>();
        servicios.AddScoped<IValidator<ActualizarProductoComando>, ActualizarProductoComandoValidador>();
        servicios.AddScoped<IManejadorComando<CrearProductoComando, ProductoRespuesta>, ManejadorCrearProducto>();
        servicios.AddScoped<IManejadorComando<ActualizarProductoComando, ProductoRespuesta>, ManejadorActualizarProducto>();
        servicios.AddScoped<IManejadorComando<EliminarProductoComando, int>, ManejadorEliminarProducto>();
        servicios.AddScoped<IManejadorConsulta<BuscarProductosConsulta, IReadOnlyList<ProductoListadoRespuesta>>, ManejadorBuscarProductos>();
        servicios.AddScoped<IManejadorConsulta<ObtenerProductoPorIdConsulta, ProductoListadoRespuesta>, ManejadorObtenerProductoPorId>();
        servicios.AddSingleton(TimeProvider.System);
        return servicios;
    }
}
