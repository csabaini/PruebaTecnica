using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Tickets;
using HelpDesk.Domain.Entidades;

namespace HelpDesk.Application.Abstracciones;

public interface ITicketRepositorio
{
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    Task<ResultadoPaginado<Ticket>> SearchAsync(CriteriosBusquedaTicket criteria, CancellationToken cancellationToken);

    void Add(Ticket ticket);
}
