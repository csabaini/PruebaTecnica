using System.Security.Claims;
using HelpDesk.Application.Abstracciones;

namespace HelpDesk.Api.Autenticacion;

public sealed class UsuarioActualHttp : IUsuarioActual
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioActualHttp(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string Email =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email)
        ?? throw new InvalidOperationException("No hay un usuario autenticado en la solicitud actual.");
}
