using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Productos.Application.Productos.Comandos;
using Productos.Domain;

namespace Productos.Api.ManejoErrores;

public sealed class ManejadorErroresSolicitud(IProblemDetailsService detallesProblema) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto, Exception excepcion, CancellationToken cancelacion)
    {
        var problema = excepcion switch
        {
            ValidationException validacion => new ProblemaSolicitudInvalida
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Producto inválido",
                Detail = "La solicitud contiene datos inválidos.",
                Errors = validacion.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(error => error.ErrorMessage).ToArray())
            },
            ExcepcionDominio => CrearProblema(StatusCodes.Status400BadRequest, "Producto inválido", excepcion.Message),
            ProductoNoEncontradoException => CrearProblema(
                StatusCodes.Status404NotFound, "Producto no encontrado", excepcion.Message),
            BadHttpRequestException { StatusCode: StatusCodes.Status400BadRequest } => CrearProblema(
                StatusCodes.Status400BadRequest, "Solicitud inválida",
                "La solicitud contiene datos mal formados o valores de un tipo incorrecto."),
            BadHttpRequestException { StatusCode: StatusCodes.Status415UnsupportedMediaType } => CrearProblema(
                StatusCodes.Status415UnsupportedMediaType, "Tipo de contenido no admitido",
                "Envía el cuerpo de la solicitud como JSON."),
            BadHttpRequestException solicitudInvalida => CrearProblema(solicitudInvalida.StatusCode, "Solicitud inválida"),
            RetryLimitExceededException => CrearProblemaBaseNoDisponible(),
            NpgsqlException errorPostgres when errorPostgres is not PostgresException || errorPostgres.IsTransient
                => CrearProblemaBaseNoDisponible(),
            _ => CrearProblema(StatusCodes.Status500InternalServerError, "Error interno")
        };

        contexto.Response.StatusCode = problema.Status!.Value;
        return await detallesProblema.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            Exception = excepcion,
            ProblemDetails = problema
        });
    }

    private static ProblemDetails CrearProblemaBaseNoDisponible() => CrearProblema(
        StatusCodes.Status503ServiceUnavailable, "Base de datos no disponible",
        "No se pudo acceder a PostgreSQL después de reintentar.");

    private static ProblemDetails CrearProblema(int estado, string titulo, string? detalle = null) => new()
    {
        Status = estado,
        Title = titulo,
        Detail = detalle
    };
}
