using System.ComponentModel.DataAnnotations;
using HelpDesk.Application.Comun.Excepciones;

namespace HelpDesk.Application.Comun.Validacion;

public static class ValidadorSolicitud
{
    public static void EnsureValid<T>(T instance)
        where T : notnull
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(instance);

        if (Validator.TryValidateObject(instance, context, results, validateAllProperties: true))
        {
            return;
        }

        var errors = results
            .SelectMany(result => (result.MemberNames.Any() ? result.MemberNames : [string.Empty])
                .Select(member => (Member: ToCamelCase(member), Message: result.ErrorMessage ?? "El valor no es válido.")))
            .GroupBy(error => error.Member)
            .ToDictionary(group => group.Key, group => group.Select(error => error.Message).Distinct().ToArray());

        throw new ExcepcionValidacionSolicitud(errors);
    }

    private static string ToCamelCase(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];
}
