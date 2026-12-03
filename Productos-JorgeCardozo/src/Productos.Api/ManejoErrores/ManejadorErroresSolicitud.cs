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
        var estado = excepcion switch
        {
            ExcepcionDominio => StatusCodes.Status400BadRequest,
            ValidationException => StatusCodes.Status400BadRequest,
            ProductoNoEncontradoException => StatusCodes.Status404NotFound,
            BadHttpRequestException solicitudInvalida => solicitudInvalida.StatusCode,
            RetryLimitExceededException => StatusCodes.Status503ServiceUnavailable,
            NpgsqlException errorPostgres when errorPostgres is not PostgresException || errorPostgres.IsTransient
                => StatusCodes.Status503ServiceUnavailable,
            _ => 0
        };
        if (estado == 0)
            return false;

        contexto.Response.StatusCode = estado;
        return await detallesProblema.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            Exception = excepcion,
            ProblemDetails = new ProblemDetails
            {
                Status = estado,
                Title = estado switch
                {
                    StatusCodes.Status503ServiceUnavailable => "Base de datos no disponible",
                    StatusCodes.Status404NotFound => "Producto no encontrado",
                    _ when excepcion is ExcepcionDominio or ValidationException => "Producto inválido",
                    _ => "Solicitud inválida"
                },
                Detail = estado switch
                {
                    StatusCodes.Status503ServiceUnavailable => "No se pudo acceder a PostgreSQL después de reintentar.",
                    StatusCodes.Status404NotFound => excepcion.Message,
                    _ when excepcion is ExcepcionDominio => excepcion.Message,
                    _ when excepcion is ValidationException => "La solicitud contiene datos inválidos.",
                    _ => "El cuerpo JSON es inválido o contiene tipos de datos incorrectos."
                },
                Extensions = excepcion is ValidationException validacion
                    ? new Dictionary<string, object?>
                    {
                        ["errors"] = validacion.Errors
                            .GroupBy(error => error.PropertyName)
                            .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(error => error.ErrorMessage).ToArray())
                    }
                    : new Dictionary<string, object?>()
            }
        });
    }
}
