using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Application.Comun.Validacion;

[AttributeUsage(AttributeTargets.Property)]
public sealed class EnumDefinidoAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || Enum.IsDefined(value.GetType(), value))
        {
            return ValidationResult.Success;
        }

        var fieldName = ToCamelCase(validationContext.MemberName ?? validationContext.DisplayName);
        var allowedValues = string.Join(", ", Enum.GetNames(value.GetType()));
        string[] memberNames = validationContext.MemberName is null ? [] : [validationContext.MemberName];

        return new ValidationResult($"El campo '{fieldName}' debe ser uno de: {allowedValues}.", memberNames);
    }

    private static string ToCamelCase(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];
}
