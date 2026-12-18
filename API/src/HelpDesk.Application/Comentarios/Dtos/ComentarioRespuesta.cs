namespace HelpDesk.Application.Comentarios.Dtos;

public sealed record ComentarioRespuesta(
    Guid Id,
    Guid TicketId,
    string Text,
    DateTime CreatedAt,
    string CreatedBy,
    string CreatedByName);
