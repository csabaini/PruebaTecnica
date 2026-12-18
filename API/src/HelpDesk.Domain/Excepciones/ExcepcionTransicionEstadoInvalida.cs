using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.Domain.Excepciones;

public sealed class ExcepcionTransicionEstadoInvalida : ExcepcionReglaNegocio
{
    public ExcepcionTransicionEstadoInvalida(TicketEstado currentStatus, TicketEstado requestedStatus)
        : base($"Un ticket no puede pasar del estado '{currentStatus}' a '{requestedStatus}'.")
    {
        CurrentStatus = currentStatus;
        RequestedStatus = requestedStatus;
    }

    public TicketEstado CurrentStatus { get; }

    public TicketEstado RequestedStatus { get; }
}
