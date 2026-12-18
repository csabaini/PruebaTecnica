using HelpDesk.Domain.Comun;

namespace HelpDesk.Domain.Entidades;

public sealed class Comentario
{
    private Comentario()
    {
        Text = string.Empty;
        CreatedBy = null!;
    }

    public Guid Id { get; private set; }

    public Guid TicketId { get; private set; }

    public string Text { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Guid CreatedById { get; private set; }

    public Usuario CreatedBy { get; private set; }

    public static Comentario Create(Ticket ticket, string text, Usuario createdBy, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentNullException.ThrowIfNull(createdBy);
        ticket.EnsureAcceptsComments();

        return new Comentario
        {
            Id = Guid.NewGuid(),
            TicketId = Comprobar.NotEmpty(ticket.Id, nameof(TicketId)),
            Text = Comprobar.LengthBetween(
                text,
                RestriccionesCampos.CommentTextMinLength,
                RestriccionesCampos.CommentTextMaxLength,
                nameof(Text)),
            CreatedById = Comprobar.NotEmpty(createdBy.Id, nameof(CreatedById)),
            CreatedBy = createdBy,
            CreatedAt = utcNow
        };
    }
}
