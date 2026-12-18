using HelpDesk.Domain.Entidades;

namespace HelpDesk.Application.Usuarios;

public interface IRegistroUsuarios
{
    Task<Usuario> GetOrCreateCurrentAsync(CancellationToken cancellationToken);
}
