using System.ComponentModel.DataAnnotations;
using Productos.Api.ManejoErrores;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Productos.Comandos;
using Productos.Application.Productos.Consultas;

namespace Productos.Api.Rutas;

public sealed record CrearProductoSolicitud(
    [property: Required] string? Nombre,
    [property: Required] long? Precio,
    [property: Required] int? Stock,
    [property: Required] int? StockMinimo);

public sealed record ActualizarProductoSolicitud(
    [property: Required] string? Nombre,
    [property: Required] long? Precio,
    [property: Required] int? Stock,
    [property: Required] int? StockMinimo);

public static class RutasProductos
{
    public static IEndpointRouteBuilder MapearRutasProductos(this IEndpointRouteBuilder rutas)
    {
        var productos = rutas.MapGroup("/v1/api/productos")
            .WithTags("Productos")
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        productos.MapGet("", async (
                string? search,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var listado = await emisor.Enviar(new BuscarProductosConsulta(search), cancelacion);
                return TypedResults.Ok(listado);
            })
            .WithName("BuscarProductos")
            .WithSummary("Lista los productos")
            .WithDescription("El parámetro opcional `search` filtra por nombre sin distinguir mayúsculas. Devuelve una lista vacía si no hay coincidencias.")
            .Produces<IReadOnlyList<ProductoListadoRespuesta>>(StatusCodes.Status200OK);

        productos.MapGet("/{id:int}", async (
                int id,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var producto = await emisor.Enviar(new ObtenerProductoPorIdConsulta(id), cancelacion);
                return TypedResults.Ok(producto);
            })
            .WithName("ObtenerProductoPorId")
            .WithSummary("Obtiene un producto por ID")
            .Produces<ProductoListadoRespuesta>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        productos.MapPost("", async (
                CrearProductoSolicitud solicitud,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var producto = await emisor.Enviar(
                    new CrearProductoComando(solicitud.Nombre, solicitud.Precio, solicitud.Stock, solicitud.StockMinimo), cancelacion);
                return TypedResults.CreatedAtRoute(producto, "ObtenerProductoPorId", new { id = producto.Id });
            })
            .WithName("CrearProducto")
            .WithSummary("Crea un producto")
            .WithDescription("La respuesta `201` incluye la URL del producto en `Location`. Si falla la validación, `errors` contiene una lista de mensajes por campo.")
            .Produces<ProductoRespuesta>(StatusCodes.Status201Created)
            .Produces<ProblemaSolicitudInvalida>(StatusCodes.Status400BadRequest, "application/problem+json")
            .ProducesProblem(StatusCodes.Status415UnsupportedMediaType);

        productos.MapPut("/{id}", async (
                int id,
                ActualizarProductoSolicitud solicitud,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var producto = await emisor.Enviar(
                    new ActualizarProductoComando(
                        id, solicitud.Nombre, solicitud.Precio, solicitud.Stock, solicitud.StockMinimo), cancelacion);
                return TypedResults.Ok(producto);
            })
            .WithName("ActualizarProducto")
            .WithSummary("Reemplaza los datos de un producto")
            .WithDescription("Requiere `nombre`, `precio`, `stock` y `stockMinimo`. Si falla la validación, `errors` contiene una lista de mensajes por campo.")
            .Produces<ProductoRespuesta>(StatusCodes.Status200OK)
            .Produces<ProblemaSolicitudInvalida>(StatusCodes.Status400BadRequest, "application/problem+json")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status415UnsupportedMediaType);

        productos.MapPatch("/{id}", async (
                int id,
                ActualizarProductoParcialSolicitud solicitud,
                IEmisor emisor,
                CancellationToken cancelacion) =>
            {
                var comando = new ActualizarProductoComando(
                    id, solicitud.Nombre, solicitud.Precio, solicitud.Stock, solicitud.StockMinimo, EsParcial: true);
                var producto = await emisor.Enviar(comando, cancelacion);
                return TypedResults.Ok(producto);
            })
            .WithName("ActualizarProductoParcial")
            .WithSummary("Actualiza uno o más campos de un producto")
            .WithDescription("Conserva los campos omitidos. Requiere al menos un campo conocido con un valor distinto de `null`. Si falla la validación, `errors` contiene una lista de mensajes por campo.")
            .Produces<ProductoRespuesta>(StatusCodes.Status200OK)
            .Produces<ProblemaSolicitudInvalida>(StatusCodes.Status400BadRequest, "application/problem+json")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status415UnsupportedMediaType);

        productos.MapDelete("/{id}", async (int id, IEmisor emisor, CancellationToken cancelacion) =>
            {
                await emisor.Enviar(new EliminarProductoComando(id), cancelacion);
                return TypedResults.NoContent();
            })
            .WithName("EliminarProducto")
            .WithSummary("Elimina un producto")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return rutas;
    }
}
