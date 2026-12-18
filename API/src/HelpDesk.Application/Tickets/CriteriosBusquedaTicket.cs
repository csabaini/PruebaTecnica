using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.Application.Tickets;

public sealed record CriteriosBusquedaTicket(
    TicketEstado? Status,
    TicketPrioridad? Priority,
    string? SearchText,
    int Page,
    int PageSize,
    CampoOrdenTicket SortBy,
    DireccionOrden SortDirection);
