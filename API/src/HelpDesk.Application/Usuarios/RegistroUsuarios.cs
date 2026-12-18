using System.Globalization;
using HelpDesk.Application.Abstracciones;
using HelpDesk.Domain.Comun;
using HelpDesk.Domain.Entidades;
using Microsoft.Extensions.Logging;

namespace HelpDesk.Application.Usuarios;

public sealed class RegistroUsuarios : IRegistroUsuarios
{
    private static readonly char[] SeparadoresNombre = ['.', '_', '-', '+'];

    private readonly IUsuarioRepositorio _userRepository;
    private readonly IUsuarioActual _currentUser;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<RegistroUsuarios> _logger;

    public RegistroUsuarios(
        IUsuarioRepositorio userRepository,
        IUsuarioActual currentUser,
        TimeProvider timeProvider,
        ILogger<RegistroUsuarios> logger)
    {
        _userRepository = userRepository;
        _currentUser = currentUser;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<Usuario> GetOrCreateCurrentAsync(CancellationToken cancellationToken)
    {
        var email = _currentUser.Email.Trim().ToLowerInvariant();

        var existing = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var user = Usuario.Create(email, BuildDisplayName(email), _timeProvider.GetUtcNow().UtcDateTime);
        _userRepository.Add(user);

        _logger.LogInformation("Usuario {UserId} registrado por primera vez con el correo {Email}", user.Id, user.Email);

        return user;
    }

    public static string BuildDisplayName(string email)
    {
        var localPart = email.Split('@')[0];
        var words = localPart
            .Split(SeparadoresNombre, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(word));

        var displayName = string.Join(' ', words);

        if (displayName.Length < RestriccionesCampos.DisplayNameMinLength)
        {
            displayName = email;
        }

        return displayName.Length > RestriccionesCampos.DisplayNameMaxLength
            ? displayName[..RestriccionesCampos.DisplayNameMaxLength]
            : displayName;
    }
}
