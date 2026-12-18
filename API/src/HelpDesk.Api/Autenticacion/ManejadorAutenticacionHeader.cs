using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using HelpDesk.Domain.Comun;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HelpDesk.Api.Autenticacion;

public sealed partial class ManejadorAutenticacionHeader : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ManejadorAutenticacionHeader(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IProblemDetailsService problemDetailsService)
        : base(options, logger, encoder)
    {
        _problemDetailsService = problemDetailsService;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ConstantesAutenticacionHeader.HeaderName, out var headerValues))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var email = headerValues.ToString().Trim().ToLowerInvariant();

        if (email.Length > RestriccionesCampos.EmailMaxLength || !EmailPattern().IsMatch(email))
        {
            Logger.LogWarning("Se rechazó una solicitud con el encabezado {HeaderName} no válido", ConstantesAutenticacionHeader.HeaderName);
            return Task.FromResult(AuthenticateResult.Fail($"El encabezado {ConstantesAutenticacionHeader.HeaderName} debe ser un correo electrónico válido."));
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, email), new Claim(ClaimTypes.Email, email), new Claim(ClaimTypes.Name, email)],
            Scheme.Name);

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;

        var authenticateResult = await HandleAuthenticateOnceSafeAsync();
        var detail = authenticateResult.Failure?.Message
            ?? $"El encabezado {ConstantesAutenticacionHeader.HeaderName} es obligatorio.";

        await _problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = Context,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "No autorizado",
                Detail = detail
            }
        });
    }

    [GeneratedRegex(@"^[a-z0-9][a-z0-9._%+\-]*@[a-z0-9](?:[a-z0-9\-]*[a-z0-9])?(?:\.[a-z0-9](?:[a-z0-9\-]*[a-z0-9])?)+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailPattern();
}
