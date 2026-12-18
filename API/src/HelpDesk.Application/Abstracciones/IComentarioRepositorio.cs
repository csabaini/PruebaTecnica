using HelpDesk.Domain.Entidades;

namespace HelpDesk.Application.Abstracciones;

public interface IComentarioRepositorio
{
    Task<IReadOnlyList<Comentario>> GetByTicketIdAsync(Guid ticketId, CancellationToken cancellationToken);

    void Add(Comentario comment);
}
