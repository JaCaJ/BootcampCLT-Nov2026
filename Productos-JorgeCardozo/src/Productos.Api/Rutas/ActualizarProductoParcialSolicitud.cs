using System.Text.Json;
using System.Text.Json.Serialization;

namespace Productos.Api.Rutas;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class ActualizarProductoParcialSolicitud
{
    // Una propiedad omitida conserva null. Enviar null explícitamente es inválido.
    public string? Nombre
    {
        get;
        init => field = value ?? throw new JsonException("El nombre no puede ser nulo.");
    }

    public long? Precio
    {
        get;
        init => field = value ?? throw new JsonException("El precio no puede ser nulo.");
    }

    public int? Stock
    {
        get;
        init => field = value ?? throw new JsonException("El stock no puede ser nulo.");
    }

    public int? StockMinimo
    {
        get;
        init => field = value ?? throw new JsonException("El stock mínimo no puede ser nulo.");
    }
}
