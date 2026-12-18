using HelpDesk.Application.Comentarios.Dtos;
using HelpDesk.Domain.Entidades;

namespace HelpDesk.Application.Comentarios;

public static class ComentarioMapeos
{
    public static ComentarioRespuesta ToResponse(this Comentario comment) =>
        new(comment.Id, comment.TicketId, comment.Text, comment.CreatedAt, comment.CreatedBy.Email, comment.CreatedBy.DisplayName);
}
