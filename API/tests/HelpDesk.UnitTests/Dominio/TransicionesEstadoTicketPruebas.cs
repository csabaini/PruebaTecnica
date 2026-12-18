using HelpDesk.Domain.Enumeraciones;
using HelpDesk.Domain.Reglas;

namespace HelpDesk.UnitTests.Dominio;

public sealed class TransicionesEstadoTicketPruebas
{
    [Fact]
    public void GetAllowedTargets_ForClosed_ReturnsEmpty()
    {
        Assert.Empty(TransicionesEstadoTicket.GetAllowedTargets(TicketEstado.Closed));
    }

    [Fact]
    public void GetAllowedTargets_ForOpen_ReturnsInProgressAndClosed()
    {
        var targets = TransicionesEstadoTicket.GetAllowedTargets(TicketEstado.Open);

        Assert.Equal([TicketEstado.InProgress, TicketEstado.Closed], targets);
    }

    [Theory]
    [InlineData(TicketEstado.Open)]
    [InlineData(TicketEstado.InProgress)]
    [InlineData(TicketEstado.Resolved)]
    [InlineData(TicketEstado.Closed)]
    public void CanTransition_ToSameStatus_IsNeverAllowed(TicketEstado status)
    {
        Assert.False(TransicionesEstadoTicket.CanTransition(status, status));
    }
}
