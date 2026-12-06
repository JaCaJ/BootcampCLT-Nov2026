using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Comportamientos;

namespace Productos.Application;

public static class InyeccionDependencias
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        var ensamblado = typeof(InyeccionDependencias).Assembly;

        servicios.AddScoped<IEmisor, Emisor>();
        servicios.AddScoped(typeof(IComportamiento<,>), typeof(ComportamientoRegistro<,>));
        servicios.AddScoped(typeof(IComportamiento<,>), typeof(ComportamientoValidacion<,>));
        servicios.AddValidatorsFromAssembly(ensamblado, includeInternalTypes: true);

        foreach (var implementacion in ensamblado.GetTypes()
                     .Where(tipo => tipo is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }))
        {
            foreach (var contrato in implementacion.GetInterfaces()
                         .Where(tipo => tipo.IsGenericType
                             && tipo.GetGenericTypeDefinition() == typeof(IManejadorMensaje<,>)))
            {
                servicios.AddScoped(contrato, implementacion);
            }
        }

        servicios.AddSingleton(TimeProvider.System);
        return servicios;
    }
}
