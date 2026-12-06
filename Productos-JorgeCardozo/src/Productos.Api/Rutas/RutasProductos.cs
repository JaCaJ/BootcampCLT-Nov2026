using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Productos.Comandos;
using Productos.Application.Productos.Consultas;

namespace Productos.Api.Rutas;

public sealed record CrearProductoSolicitud(string? Nombre, long? Precio, int? Stock, int? StockMinimo);
public sealed record ActualizarProductoSolicitud(string? Nombre, long? Precio, int? Stock, int? StockMinimo);

public static class RutasProductos
{
    public static IEndpointRouteBuilder MapearRutasProductos(this IEndpointRouteBuilder rutas)
    {
        rutas.MapGet("/v1/api/productos", async (
                string? search,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var productos = await emisor.Consultar<BuscarProductosConsulta, IReadOnlyList<ProductoListadoRespuesta>>(
                    new BuscarProductosConsulta(search), cancelacion);
                return TypedResults.Ok(productos);
            })
            .WithName("BuscarProductos")
            .WithTags("Productos")
            .Produces<IReadOnlyList<ProductoListadoRespuesta>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        rutas.MapGet("/v1/api/productos/{id:int}", async (
                int id,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var producto = await emisor.Consultar<ObtenerProductoPorIdConsulta, ProductoListadoRespuesta>(
                    new ObtenerProductoPorIdConsulta(id), cancelacion);
                return TypedResults.Ok(producto);
            })
            .WithName("ObtenerProductoPorId")
            .WithTags("Productos")
            .Produces<ProductoListadoRespuesta>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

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
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        rutas.MapPut("/v1/api/productos/{id}", async (
                int id,
                ActualizarProductoSolicitud solicitud,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var producto = await emisor.Enviar<ActualizarProductoComando, ProductoRespuesta>(
                    new ActualizarProductoComando(
                        id, solicitud.Nombre, solicitud.Precio, solicitud.Stock, solicitud.StockMinimo), cancelacion);
                return TypedResults.Ok(producto);
            })
            .WithName("ActualizarProducto")
            .WithTags("Productos")
            .Produces<ProductoRespuesta>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        rutas.MapPatch("/v1/api/productos/{id}", async (
                int id,
                ActualizarProductoParcialSolicitud solicitud,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var comando = new ActualizarProductoComando(
                    id, solicitud.Nombre, solicitud.Precio, solicitud.Stock, solicitud.StockMinimo, EsParcial: true);
                var producto = await emisor.Enviar<ActualizarProductoComando, ProductoRespuesta>(comando, cancelacion);
                return TypedResults.Ok(producto);
            })
            .WithName("ActualizarProductoParcial")
            .WithTags("Productos")
            .Produces<ProductoRespuesta>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        rutas.MapDelete("/v1/api/productos/{id}", async (int id, IEmisor emisor, CancellationToken cancelacion) =>
            {
                await emisor.Enviar<EliminarProductoComando, int>(new EliminarProductoComando(id), cancelacion);
                return TypedResults.NoContent();
            })
            .WithName("EliminarProducto")
            .WithTags("Productos")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return rutas;
    }

}
