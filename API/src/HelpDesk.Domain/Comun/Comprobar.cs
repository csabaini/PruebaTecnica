using HelpDesk.Domain.Excepciones;

namespace HelpDesk.Domain.Comun;

internal static class Comprobar
{
    public static string LengthBetween(string? value, int minLength, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ExcepcionValidacionDominio(fieldName, $"El campo '{ToCamelCase(fieldName)}' es obligatorio.");
        }

        if (value.Length < minLength || value.Length > maxLength)
        {
            throw new ExcepcionValidacionDominio(
                fieldName,
                $"El campo '{ToCamelCase(fieldName)}' debe tener entre {minLength} y {maxLength} caracteres.");
        }

        return value;
    }

    public static TEnum EnumDefinido<TEnum>(TEnum value, string fieldName)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ExcepcionValidacionDominio(fieldName, $"El campo '{ToCamelCase(fieldName)}' tiene un valor no válido.");
        }

        return value;
    }

    public static Guid NotEmpty(Guid value, string fieldName)
    {
        if (value == Guid.Empty)
        {
            throw new ExcepcionValidacionDominio(fieldName, $"El campo '{ToCamelCase(fieldName)}' es obligatorio.");
        }

        return value;
    }

    private static string ToCamelCase(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];
}
