using HelpDesk.Application.Abstracciones;
using HelpDesk.Application.Comentarios.Dtos;
using HelpDesk.Application.Comun.Excepciones;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Application.Usuarios;
using HelpDesk.Domain.Entidades;
using Microsoft.Extensions.Logging;

namespace HelpDesk.Application.Comentarios;

public sealed class ComentarioServicio : IComentarioServicio
{
    private readonly ITicketRepositorio _ticketRepository;
    private readonly IComentarioRepositorio _commentRepository;
    private readonly IUnidadDeTrabajo _unitOfWork;
    private readonly IRegistroUsuarios _userRegistry;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<ComentarioServicio> _logger;

    public ComentarioServicio(
        ITicketRepositorio ticketRepository,
        IComentarioRepositorio commentRepository,
        IUnidadDeTrabajo unitOfWork,
        IRegistroUsuarios userRegistry,
        TimeProvider timeProvider,
        ILogger<ComentarioServicio> logger)
    {
        _ticketRepository = ticketRepository;
        _commentRepository = commentRepository;
        _unitOfWork = unitOfWork;
        _userRegistry = userRegistry;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<ComentarioRespuesta> AddAsync(
        Guid ticketId,
        CrearComentarioSolicitud request,
        CancellationToken cancellationToken)
    {
        ValidadorSolicitud.EnsureValid(request);

        var ticket = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken)
            ?? throw new ExcepcionNoEncontrado(nameof(Ticket), ticketId);

        var author = await _userRegistry.GetOrCreateCurrentAsync(cancellationToken);

        var comment = Comentario.Create(
            ticket,
            SanitizadorEntrada.NormalizeMultiLine(request.Text)!,
            author,
            _timeProvider.GetUtcNow().UtcDateTime);

        _commentRepository.Add(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Comentario {CommentId} agregado al ticket {TicketId} por {UserId}",
            comment.Id,
            ticket.Id,
            author.Email);

        return comment.ToResponse();
    }

    public async Task<IReadOnlyList<ComentarioRespuesta>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        if (!await _ticketRepository.ExistsAsync(ticketId, cancellationToken))
        {
            throw new ExcepcionNoEncontrado(nameof(Ticket), ticketId);
        }

        var comments = await _commentRepository.GetByTicketIdAsync(ticketId, cancellationToken);

        return comments.Select(comment => comment.ToResponse()).ToList();
    }
}
