using HelpDesk.Application.Comentarios.Dtos;

namespace HelpDesk.Application.Comentarios;

public interface IComentarioServicio
{
    Task<ComentarioRespuesta> AddAsync(Guid ticketId, CrearComentarioSolicitud request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ComentarioRespuesta>> GetByTicketIdAsync(Guid ticketId, CancellationToken cancellationToken);
}
