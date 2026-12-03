using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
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
            BadHttpRequestException solicitudInvalida => solicitudInvalida.StatusCode,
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
                Title = excepcion is ExcepcionDominio ? "Producto inválido" : "Solicitud inválida",
                Detail = excepcion is ExcepcionDominio
                    ? excepcion.Message
                    : "El cuerpo JSON es inválido o contiene tipos de datos incorrectos."
            }
        });
    }
}
