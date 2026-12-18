using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.Domain.Reglas;

public static class TransicionesEstadoTicket
{
    private static readonly IReadOnlyDictionary<TicketEstado, TicketEstado[]> AllowedTransitions =
        new Dictionary<TicketEstado, TicketEstado[]>
        {
            [TicketEstado.Open] = [TicketEstado.InProgress, TicketEstado.Closed],
            [TicketEstado.InProgress] = [TicketEstado.Open, TicketEstado.Resolved],
            [TicketEstado.Resolved] = [TicketEstado.InProgress, TicketEstado.Closed],
            [TicketEstado.Closed] = []
        };

    public static bool CanTransition(TicketEstado from, TicketEstado to) =>
        AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyCollection<TicketEstado> GetAllowedTargets(TicketEstado from) =>
        AllowedTransitions.TryGetValue(from, out var targets) ? targets : [];
}
