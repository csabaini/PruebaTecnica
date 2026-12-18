using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HelpDesk.Api.ManejoErrores;

public static class FabricaRespuestaValidacion
{
    public const string ValidationTitle = "Se produjeron uno o más errores de validación.";

    public static IActionResult Create(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .GroupBy(entry => NormalizeKey(entry.Key))
            .ToDictionary(
                group => group.Key,
                group => group
                    .SelectMany(entry => entry.Value!.Errors.Select(error => DescribeError(group.Key, error)))
                    .Distinct()
                    .ToArray());

        var problemDetailsFactory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = problemDetailsFactory.CreateValidationProblemDetails(
            context.HttpContext,
            new ModelStateDictionary(),
            StatusCodes.Status400BadRequest,
            ValidationTitle);

        foreach (var (key, messages) in errors)
        {
            problem.Errors[key] = messages;
        }

        return new BadRequestObjectResult(problem)
        {
            ContentTypes = { "application/problem+json" }
        };
    }

    private static string DescribeError(string field, ModelError error)
    {
        if (!string.IsNullOrEmpty(error.ErrorMessage))
        {
            return error.ErrorMessage;
        }

        if (error.Exception is not JsonException jsonException)
        {
            return "El valor enviado no es válido.";
        }

        if (jsonException.Message.Contains("could not be mapped", StringComparison.Ordinal))
        {
            return $"El campo '{field}' no está permitido.";
        }

        if (jsonException.Message.Contains("could not be converted", StringComparison.Ordinal) && field.Length > 0)
        {
            return $"El valor enviado para el campo '{field}' no es válido.";
        }

        return "El cuerpo de la solicitud no es un JSON válido.";
    }

    private static string NormalizeKey(string key)
    {
        var trimmed = key == "$" ? string.Empty : key.StartsWith("$.", StringComparison.Ordinal) ? key[2..] : key;
        return string.IsNullOrEmpty(trimmed) || !char.IsUpper(trimmed[0])
            ? trimmed
            : char.ToLowerInvariant(trimmed[0]) + trimmed[1..];
    }
}
