using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.Application.Tickets.Dtos;

public sealed record TicketRespuesta(
    Guid Id,
    string Title,
    string Description,
    TicketPrioridad Priority,
    TicketEstado Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string CreatedBy,
    string CreatedByName,
    IReadOnlyCollection<TicketEstado> AllowedStatusTransitions);
