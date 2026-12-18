using HelpDesk.Application.Abstracciones;
using HelpDesk.Application.Comun.Excepciones;
using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Tickets;
using HelpDesk.Application.Tickets.Dtos;
using HelpDesk.Application.Usuarios;
using HelpDesk.Domain.Entidades;
using HelpDesk.Domain.Enumeraciones;
using HelpDesk.Domain.Excepciones;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace HelpDesk.UnitTests.Aplicacion.Servicios;

public sealed class TicketServicioPruebas
{
    private const string CurrentUserId = "agent.smith@contoso.com";

    private readonly ITicketRepositorio _ticketRepository = Substitute.For<ITicketRepositorio>();
    private readonly IUnidadDeTrabajo _unitOfWork = Substitute.For<IUnidadDeTrabajo>();
    private readonly IUsuarioActual _currentUser = Substitute.For<IUsuarioActual>();
    private readonly IRegistroUsuarios _userRegistry = Substitute.For<IRegistroUsuarios>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.Zero));
    private readonly TicketServicio _service;

    public TicketServicioPruebas()
    {
        _currentUser.Email.Returns(CurrentUserId);
        _userRegistry.GetOrCreateCurrentAsync(Arg.Any<CancellationToken>())
            .Returns(Usuario.Create(CurrentUserId, "Agent Smith", _timeProvider.GetUtcNow().UtcDateTime));

        _service = new TicketServicio(
            _ticketRepository,
            _unitOfWork,
            _currentUser,
            _userRegistry,
            _timeProvider,
            NullLogger<TicketServicio>.Instance);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_PersistsNormalizedTicketForCurrentUser()
    {
        var request = new CrearTicketSolicitud
        {
            Title = "   Cannot   access   SharePoint  ",
            Description = "  Access denied when opening the HR site.  ",
            Priority = TicketPrioridad.High
        };

        var response = await _service.CreateAsync(request, CancellationToken.None);

        Assert.Equal("Cannot access SharePoint", response.Title);
        Assert.Equal("Access denied when opening the HR site.", response.Description);
        Assert.Equal(TicketEstado.Open, response.Status);
        Assert.Equal(CurrentUserId, response.CreatedBy);
        Assert.Equal("Agent Smith", response.CreatedByName);
        Assert.Equal(_timeProvider.GetUtcNow().UtcDateTime, response.CreatedAt);
        _ticketRepository.Received(1).Add(Arg.Is<Ticket>(ticket => ticket.Id == response.Id));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WithInvalidRequest_ThrowsValidationExceptionAndDoesNotPersist()
    {
        var request = new CrearTicketSolicitud { Title = "abc", Description = "short", Priority = null };

        var exception = await Assert.ThrowsAsync<ExcepcionValidacionSolicitud>(() =>
            _service.CreateAsync(request, CancellationToken.None));

        Assert.Equal(["title", "description", "priority"], exception.Errors.Keys);
        _ticketRepository.DidNotReceive().Add(Arg.Any<Ticket>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetByIdAsync_WhenTicketDoesNotExist_ThrowsNotFoundException()
    {
        _ticketRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Ticket?)null);

        await Assert.ThrowsAsync<ExcepcionNoEncontrado>(() => _service.GetByIdAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_WhenTicketExists_UpdatesFieldsAndSaves()
    {
        var ticket = ExistingTicket();
        _timeProvider.Advance(TimeSpan.FromHours(2));
        var request = new ActualizarTicketSolicitud
        {
            Title = "Updated title here",
            Description = "Updated description with details.",
            Priority = TicketPrioridad.Critical
        };

        var response = await _service.UpdateAsync(ticket.Id, request, CancellationToken.None);

        Assert.Equal("Updated title here", response.Title);
        Assert.Equal(TicketPrioridad.Critical, response.Priority);
        Assert.Equal(_timeProvider.GetUtcNow().UtcDateTime, response.UpdatedAt);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatusAsync_WithAllowedTransition_ReturnsNextAllowedTransitions()
    {
        var ticket = ExistingTicket();

        var response = await _service.ChangeStatusAsync(
            ticket.Id,
            new CambiarEstadoTicketSolicitud { Status = TicketEstado.InProgress },
            CancellationToken.None);

        Assert.Equal(TicketEstado.InProgress, response.Status);
        Assert.Equal([TicketEstado.Open, TicketEstado.Resolved], response.AllowedStatusTransitions);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatusAsync_WithForbiddenTransition_ThrowsAndDoesNotSave()
    {
        var ticket = ExistingTicket();

        await Assert.ThrowsAsync<ExcepcionTransicionEstadoInvalida>(() => _service.ChangeStatusAsync(
            ticket.Id,
            new CambiarEstadoTicketSolicitud { Status = TicketEstado.Resolved },
            CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatusAsync_WithoutStatus_ThrowsValidationException()
    {
        await Assert.ThrowsAsync<ExcepcionValidacionSolicitud>(() => _service.ChangeStatusAsync(
            Guid.NewGuid(),
            new CambiarEstadoTicketSolicitud(),
            CancellationToken.None));
    }

    [Fact]
    public async Task SearchAsync_WithoutParameters_UsesDefaultPagingAndSorting()
    {
        CriteriosBusquedaTicket? captured = null;
        _ticketRepository
            .SearchAsync(Arg.Do<CriteriosBusquedaTicket>(criteria => captured = criteria), Arg.Any<CancellationToken>())
            .Returns(new ResultadoPaginado<Ticket>([], 1, 10, 0));

        await _service.SearchAsync(new ParametrosConsultaTicket { Q = "   " }, CancellationToken.None);

        Assert.NotNull(captured);
        Assert.Equal(1, captured.Page);
        Assert.Equal(10, captured.PageSize);
        Assert.Equal(CampoOrdenTicket.CreatedAt, captured.SortBy);
        Assert.Equal(DireccionOrden.Desc, captured.SortDirection);
        Assert.Null(captured.SearchText);
    }

    [Fact]
    public async Task SearchAsync_MapsRepositoryPageToResponses()
    {
        var ticket = ExistingTicket();
        _ticketRepository
            .SearchAsync(Arg.Any<CriteriosBusquedaTicket>(), Arg.Any<CancellationToken>())
            .Returns(new ResultadoPaginado<Ticket>([ticket], 2, 1, 3));

        var result = await _service.SearchAsync(
            new ParametrosConsultaTicket { Q = " vpn ", Page = 2, PageSize = 1, Status = TicketEstado.Open },
            CancellationToken.None);

        Assert.Equal(ticket.Id, Assert.Single(result.Items).Id);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
        await _ticketRepository.Received(1).SearchAsync(
            Arg.Is<CriteriosBusquedaTicket>(criteria => criteria.SearchText == "vpn" && criteria.Status == TicketEstado.Open),
            Arg.Any<CancellationToken>());
    }

    private Ticket ExistingTicket()
    {
        var ticket = Ticket.Create(
            "VPN is not connecting",
            "The VPN client keeps showing a timeout error.",
            TicketPrioridad.Medium,
            Usuario.Create("requester@contoso.com", "Requester", _timeProvider.GetUtcNow().UtcDateTime),
            _timeProvider.GetUtcNow().UtcDateTime);

        _ticketRepository.GetByIdAsync(ticket.Id, Arg.Any<CancellationToken>()).Returns(ticket);
        return ticket;
    }
}
