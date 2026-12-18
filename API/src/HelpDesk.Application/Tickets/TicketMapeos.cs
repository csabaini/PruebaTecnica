using HelpDesk.Application.Tickets.Dtos;
using HelpDesk.Domain.Entidades;
using HelpDesk.Domain.Reglas;

namespace HelpDesk.Application.Tickets;

public static class TicketMapeos
{
    public static TicketRespuesta ToResponse(this Ticket ticket) =>
        new(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Priority,
            ticket.Status,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            ticket.CreatedBy.Email,
            ticket.CreatedBy.DisplayName,
            TransicionesEstadoTicket.GetAllowedTargets(ticket.Status));
}
