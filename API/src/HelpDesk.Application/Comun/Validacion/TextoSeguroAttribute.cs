using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Application.Comun.Validacion;

[AttributeUsage(AttributeTargets.Property)]
public sealed class TextoSeguroAttribute : ValidationAttribute
{
    public TextoSeguroAttribute(int minLength, int maxLength)
    {
        MinLength = minLength;
        MaxLength = maxLength;
    }

    public int MinLength { get; }

    public int MaxLength { get; }

    public bool AllowLineBreaks { get; init; }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string text)
        {
            return ValidationResult.Success;
        }

        var normalized = AllowLineBreaks
            ? SanitizadorEntrada.NormalizeMultiLine(text)!
            : SanitizadorEntrada.NormalizeSingleLine(text)!;

        if (normalized.Length == 0)
        {
            return ValidationResult.Success;
        }

        var fieldName = ToCamelCase(validationContext.MemberName ?? validationContext.DisplayName);
        string[] memberNames = validationContext.MemberName is null ? [] : [validationContext.MemberName];

        if (normalized.Length < MinLength || normalized.Length > MaxLength)
        {
            var rule = MinLength > 0
                ? $"entre {MinLength} y {MaxLength} caracteres"
                : $"como máximo {MaxLength} caracteres";

            return new ValidationResult($"El campo '{fieldName}' debe tener {rule}. Se ingresaron {normalized.Length}.", memberNames);
        }

        if (SanitizadorEntrada.ContainsForbiddenCharacters(normalized, AllowLineBreaks))
        {
            return new ValidationResult($"El campo '{fieldName}' contiene caracteres no permitidos.", memberNames);
        }

        return ValidationResult.Success;
    }

    private static string ToCamelCase(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];
}
