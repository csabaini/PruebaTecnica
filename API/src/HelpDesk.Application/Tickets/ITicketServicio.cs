using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Tickets.Dtos;

namespace HelpDesk.Application.Tickets;

public interface ITicketServicio
{
    Task<ResultadoPaginado<TicketRespuesta>> SearchAsync(ParametrosConsultaTicket query, CancellationToken cancellationToken);

    Task<TicketRespuesta> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<TicketRespuesta> CreateAsync(CrearTicketSolicitud request, CancellationToken cancellationToken);

    Task<TicketRespuesta> UpdateAsync(Guid id, ActualizarTicketSolicitud request, CancellationToken cancellationToken);

    Task<TicketRespuesta> ChangeStatusAsync(Guid id, CambiarEstadoTicketSolicitud request, CancellationToken cancellationToken);
}
