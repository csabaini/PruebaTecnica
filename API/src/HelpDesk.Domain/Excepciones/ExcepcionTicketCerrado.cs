namespace HelpDesk.Domain.Excepciones;

public sealed class ExcepcionTicketCerrado : ExcepcionReglaNegocio
{
    public ExcepcionTicketCerrado(Guid ticketId, string operation)
        : base($"El ticket '{ticketId}' está cerrado y no admite {operation}.")
    {
        TicketId = ticketId;
    }

    public Guid TicketId { get; }
}
