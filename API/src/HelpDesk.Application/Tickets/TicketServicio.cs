using HelpDesk.Application.Abstracciones;
using HelpDesk.Application.Comun.Excepciones;
using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Application.Tickets.Dtos;
using HelpDesk.Application.Usuarios;
using HelpDesk.Domain.Entidades;
using Microsoft.Extensions.Logging;

namespace HelpDesk.Application.Tickets;

public sealed class TicketServicio : ITicketServicio
{
    private readonly ITicketRepositorio _ticketRepository;
    private readonly IUnidadDeTrabajo _unitOfWork;
    private readonly IUsuarioActual _currentUser;
    private readonly IRegistroUsuarios _userRegistry;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<TicketServicio> _logger;

    public TicketServicio(
        ITicketRepositorio ticketRepository,
        IUnidadDeTrabajo unitOfWork,
        IUsuarioActual currentUser,
        IRegistroUsuarios userRegistry,
        TimeProvider timeProvider,
        ILogger<TicketServicio> logger)
    {
        _ticketRepository = ticketRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _userRegistry = userRegistry;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<ResultadoPaginado<TicketRespuesta>> SearchAsync(
        ParametrosConsultaTicket query,
        CancellationToken cancellationToken)
    {
        ValidadorSolicitud.EnsureValid(query);

        var searchText = SanitizadorEntrada.NormalizeSingleLine(query.Q);

        var criteria = new CriteriosBusquedaTicket(
            query.Status,
            query.Priority,
            string.IsNullOrEmpty(searchText) ? null : searchText,
            query.Page ?? ParametrosConsultaTicket.DefaultPage,
            query.PageSize ?? ParametrosConsultaTicket.DefaultPageSize,
            query.SortBy ?? CampoOrdenTicket.CreatedAt,
            query.SortDirection ?? DireccionOrden.Desc);

        var result = await _ticketRepository.SearchAsync(criteria, cancellationToken);

        return result.Map(ticket => ticket.ToResponse());
    }

    public async Task<TicketRespuesta> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await GetExistingTicketAsync(id, cancellationToken);
        return ticket.ToResponse();
    }

    public async Task<TicketRespuesta> CreateAsync(CrearTicketSolicitud request, CancellationToken cancellationToken)
    {
        ValidadorSolicitud.EnsureValid(request);

        var author = await _userRegistry.GetOrCreateCurrentAsync(cancellationToken);

        var ticket = Ticket.Create(
            SanitizadorEntrada.NormalizeSingleLine(request.Title)!,
            SanitizadorEntrada.NormalizeMultiLine(request.Description)!,
            request.Priority!.Value,
            author,
            UtcNow());

        _ticketRepository.Add(ticket);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Ticket {TicketId} creado por {UserId} con prioridad {Priority}",
            ticket.Id,
            author.Email,
            ticket.Priority);

        return ticket.ToResponse();
    }

    public async Task<TicketRespuesta> UpdateAsync(
        Guid id,
        ActualizarTicketSolicitud request,
        CancellationToken cancellationToken)
    {
        ValidadorSolicitud.EnsureValid(request);

        var ticket = await GetExistingTicketAsync(id, cancellationToken);

        ticket.UpdateDetails(
            SanitizadorEntrada.NormalizeSingleLine(request.Title)!,
            SanitizadorEntrada.NormalizeMultiLine(request.Description)!,
            request.Priority!.Value,
            UtcNow());

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Ticket {TicketId} actualizado por {UserId}", ticket.Id, _currentUser.Email);

        return ticket.ToResponse();
    }

    public async Task<TicketRespuesta> ChangeStatusAsync(
        Guid id,
        CambiarEstadoTicketSolicitud request,
        CancellationToken cancellationToken)
    {
        ValidadorSolicitud.EnsureValid(request);

        var ticket = await GetExistingTicketAsync(id, cancellationToken);
        var previousStatus = ticket.Status;

        ticket.ChangeStatus(request.Status!.Value, UtcNow());

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Ticket {TicketId} cambió de estado de {PreviousStatus} a {NewStatus} por {UserId}",
            ticket.Id,
            previousStatus,
            ticket.Status,
            _currentUser.Email);

        return ticket.ToResponse();
    }

    private async Task<Ticket> GetExistingTicketAsync(Guid id, CancellationToken cancellationToken) =>
        await _ticketRepository.GetByIdAsync(id, cancellationToken)
        ?? throw new ExcepcionNoEncontrado(nameof(Ticket), id);

    private DateTime UtcNow() => _timeProvider.GetUtcNow().UtcDateTime;
}
