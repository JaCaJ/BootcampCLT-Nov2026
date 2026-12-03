using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Productos.Comandos;

namespace Productos.Api.Rutas;

public sealed record CrearProductoSolicitud(string? Nombre, long? Precio, int? Stock, int? StockMinimo);

public static class RutasProductos
{
    public static IEndpointRouteBuilder MapearRutasProductos(this IEndpointRouteBuilder rutas)
    {
        rutas.MapPost("/v1/api/productos", async (
                CrearProductoSolicitud solicitud,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var producto = await emisor.Enviar<CrearProductoComando, ProductoRespuesta>(
                    new CrearProductoComando(solicitud.Nombre, solicitud.Precio, solicitud.Stock, solicitud.StockMinimo), cancelacion);
                return TypedResults.Json(producto, statusCode: StatusCodes.Status201Created);
            })
            .WithName("CrearProducto")
            .WithTags("Productos")
            .Produces<ProductoRespuesta>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        return rutas;
    }
}
