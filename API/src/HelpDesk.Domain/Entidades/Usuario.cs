using HelpDesk.Domain.Comun;

namespace HelpDesk.Domain.Entidades;

public sealed class Usuario
{
    private Usuario()
    {
        Email = string.Empty;
        DisplayName = string.Empty;
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; }

    public string DisplayName { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static Usuario Create(string email, string displayName, DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            Email = Comprobar.LengthBetween(email, RestriccionesCampos.EmailMinLength, RestriccionesCampos.EmailMaxLength, nameof(Email))
                .Trim()
                .ToLowerInvariant(),
            DisplayName = Comprobar.LengthBetween(
                displayName,
                RestriccionesCampos.DisplayNameMinLength,
                RestriccionesCampos.DisplayNameMaxLength,
                nameof(DisplayName)).Trim(),
            CreatedAt = utcNow
        };
}
