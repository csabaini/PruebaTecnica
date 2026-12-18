using HelpDesk.Application.Abstracciones;
using HelpDesk.Application.Comentarios;
using HelpDesk.Application.Comentarios.Dtos;
using HelpDesk.Application.Comun.Excepciones;
using HelpDesk.Application.Usuarios;
using HelpDesk.Domain.Entidades;
using HelpDesk.Domain.Enumeraciones;
using HelpDesk.Domain.Excepciones;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace HelpDesk.UnitTests.Aplicacion.Servicios;

public sealed class ComentarioServicioPruebas
{
    private const string CurrentUserId = "agent.smith@contoso.com";

    private readonly ITicketRepositorio _ticketRepository = Substitute.For<ITicketRepositorio>();
    private readonly IComentarioRepositorio _commentRepository = Substitute.For<IComentarioRepositorio>();
    private readonly IUnidadDeTrabajo _unitOfWork = Substitute.For<IUnidadDeTrabajo>();
    private readonly IRegistroUsuarios _userRegistry = Substitute.For<IRegistroUsuarios>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 4, 1, 15, 0, 0, TimeSpan.Zero));
    private readonly ComentarioServicio _service;

    public ComentarioServicioPruebas()
    {
        _userRegistry.GetOrCreateCurrentAsync(Arg.Any<CancellationToken>())
            .Returns(Usuario.Create(CurrentUserId, "Agent Smith", _timeProvider.GetUtcNow().UtcDateTime));

        _service = new ComentarioServicio(
            _ticketRepository,
            _commentRepository,
            _unitOfWork,
            _userRegistry,
            _timeProvider,
            NullLogger<ComentarioServicio>.Instance);
    }

    [Fact]
    public async Task AddAsync_OnOpenTicket_PersistsCommentForCurrentUser()
    {
        var ticket = ExistingTicket();

        var response = await _service.AddAsync(ticket.Id, new CrearComentarioSolicitud { Text = "  Rebooted the router.  " }, CancellationToken.None);

        Assert.Equal(ticket.Id, response.TicketId);
        Assert.Equal("Rebooted the router.", response.Text);
        Assert.Equal(CurrentUserId, response.CreatedBy);
        _commentRepository.Received(1).Add(Arg.Is<Comentario>(comment => comment.Id == response.Id));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_WhenTicketDoesNotExist_ThrowsNotFoundException()
    {
        _ticketRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Ticket?)null);

        await Assert.ThrowsAsync<ExcepcionNoEncontrado>(() =>
            _service.AddAsync(Guid.NewGuid(), new CrearComentarioSolicitud { Text = "Hello there" }, CancellationToken.None));
    }

    [Fact]
    public async Task AddAsync_OnClosedTicket_ThrowsTicketClosedExceptionAndDoesNotSave()
    {
        var ticket = ExistingTicket();
        ticket.ChangeStatus(TicketEstado.Closed, _timeProvider.GetUtcNow().UtcDateTime);

        await Assert.ThrowsAsync<ExcepcionTicketCerrado>(() =>
            _service.AddAsync(ticket.Id, new CrearComentarioSolicitud { Text = "Any update?" }, CancellationToken.None));

        _commentRepository.DidNotReceive().Add(Arg.Any<Comentario>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_WithTooShortText_ThrowsValidationException()
    {
        var exception = await Assert.ThrowsAsync<ExcepcionValidacionSolicitud>(() =>
            _service.AddAsync(Guid.NewGuid(), new CrearComentarioSolicitud { Text = " x " }, CancellationToken.None));

        Assert.Contains("text", exception.Errors.Keys);
    }

    [Fact]
    public async Task GetByTicketIdAsync_WhenTicketDoesNotExist_ThrowsNotFoundException()
    {
        _ticketRepository.ExistsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(false);

        await Assert.ThrowsAsync<ExcepcionNoEncontrado>(() =>
            _service.GetByTicketIdAsync(Guid.NewGuid(), CancellationToken.None));
    }

    private Ticket ExistingTicket()
    {
        var ticket = Ticket.Create(
            "Wi-Fi is very slow",
            "Wi-Fi on the second floor is extremely slow since Monday.",
            TicketPrioridad.Low,
            Usuario.Create("requester@contoso.com", "Requester", _timeProvider.GetUtcNow().UtcDateTime),
            _timeProvider.GetUtcNow().UtcDateTime);

        _ticketRepository.GetByIdAsync(ticket.Id, Arg.Any<CancellationToken>()).Returns(ticket);
        return ticket;
    }
}
