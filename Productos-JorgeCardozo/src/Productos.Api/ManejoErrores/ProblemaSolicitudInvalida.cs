using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Productos.Api.ManejoErrores;

internal sealed class ProblemaSolicitudInvalida : ProblemDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string[]>? Errors { get; init; }
}
