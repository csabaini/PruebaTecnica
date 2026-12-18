using HelpDesk.Domain.Entidades;

namespace HelpDesk.Application.Abstracciones;

public interface IUsuarioRepositorio
{
    Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    void Add(Usuario user);
}
