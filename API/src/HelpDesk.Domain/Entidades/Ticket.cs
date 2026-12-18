using HelpDesk.Domain.Comun;
using HelpDesk.Domain.Enumeraciones;
using HelpDesk.Domain.Excepciones;
using HelpDesk.Domain.Reglas;

namespace HelpDesk.Domain.Entidades;

public sealed class Ticket
{
    private Ticket()
    {
        Title = string.Empty;
        Description = string.Empty;
        CreatedBy = null!;
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public TicketPrioridad Priority { get; private set; }

    public TicketEstado Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public Guid CreatedById { get; private set; }

    public Usuario CreatedBy { get; private set; }

    public bool IsClosed => Status == TicketEstado.Closed;

    public static Ticket Create(
        string title,
        string description,
        TicketPrioridad priority,
        Usuario createdBy,
        DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(createdBy);

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Status = TicketEstado.Open,
            CreatedById = Comprobar.NotEmpty(createdBy.Id, nameof(CreatedById)),
            CreatedBy = createdBy,
            CreatedAt = utcNow,
            UpdatedAt = utcNow
        };

        ticket.ApplyDetails(title, description, priority);
        return ticket;
    }

    public void UpdateDetails(string title, string description, TicketPrioridad priority, DateTime utcNow)
    {
        EnsureNotClosed("modificaciones");
        ApplyDetails(title, description, priority);
        UpdatedAt = utcNow;
    }

    public void ChangeStatus(TicketEstado newStatus, DateTime utcNow)
    {
        Comprobar.EnumDefinido(newStatus, nameof(Status));

        if (!TransicionesEstadoTicket.CanTransition(Status, newStatus))
        {
            throw new ExcepcionTransicionEstadoInvalida(Status, newStatus);
        }

        Status = newStatus;
        UpdatedAt = utcNow;
    }

    public void EnsureAcceptsComments() => EnsureNotClosed("comentarios");

    private void EnsureNotClosed(string operation)
    {
        if (IsClosed)
        {
            throw new ExcepcionTicketCerrado(Id, operation);
        }
    }

    private void ApplyDetails(string title, string description, TicketPrioridad priority)
    {
        Title = Comprobar.LengthBetween(title, RestriccionesCampos.TitleMinLength, RestriccionesCampos.TitleMaxLength, nameof(Title));
        Description = Comprobar.LengthBetween(
            description,
            RestriccionesCampos.DescriptionMinLength,
            RestriccionesCampos.DescriptionMaxLength,
            nameof(Description));
        Priority = Comprobar.EnumDefinido(priority, nameof(Priority));
    }
}
