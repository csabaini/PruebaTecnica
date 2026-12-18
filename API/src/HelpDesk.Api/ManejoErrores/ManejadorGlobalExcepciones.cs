using HelpDesk.Application.Comun.Excepciones;
using HelpDesk.Domain.Excepciones;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.ManejoErrores;

public sealed class ManejadorGlobalExcepciones : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<ManejadorGlobalExcepciones> _logger;

    public ManejadorGlobalExcepciones(IProblemDetailsService problemDetailsService, ILogger<ManejadorGlobalExcepciones> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = CreateProblemDetails(exception);
        LogException(httpContext, exception, problemDetails.Status!.Value);

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }

    private static ProblemDetails CreateProblemDetails(Exception exception) =>
        exception switch
        {
            ExcepcionValidacionSolicitud validationException => new HttpValidationProblemDetails(
                validationException.Errors.ToDictionary(pair => pair.Key, pair => pair.Value))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = validationException.Message
            },
            ExcepcionValidacionDominio domainValidationException => new HttpValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    [ToCamelCase(domainValidationException.FieldName)] = [domainValidationException.Message]
                })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = FabricaRespuestaValidacion.ValidationTitle
            },
            ExcepcionNoEncontrado notFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado",
                Detail = notFoundException.Message
            },
            ExcepcionReglaNegocio businessRuleException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Regla de negocio no cumplida",
                Detail = businessRuleException.Message
            },
            BadHttpRequestException badRequestException => new ProblemDetails
            {
                Status = badRequestException.StatusCode,
                Title = "Solicitud no válida",
                Detail = badRequestException.Message
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error inesperado",
                Detail = "Ocurrió un error inesperado. Utilice el traceId para encontrar el detalle en los logs del servidor."
            }
        };

    private void LogException(HttpContext httpContext, Exception exception, int statusCode)
    {
        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Excepción no controlada al procesar {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
            return;
        }

        _logger.LogWarning(
            "La solicitud {Method} {Path} falló con {StatusCode}: {Reason}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            statusCode,
            exception.Message);
    }

    private static string ToCamelCase(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];
}
