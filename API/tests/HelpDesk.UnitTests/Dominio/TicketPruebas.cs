using HelpDesk.Domain.Entidades;
using HelpDesk.Domain.Enumeraciones;
using HelpDesk.Domain.Excepciones;

namespace HelpDesk.UnitTests.Dominio;

public sealed class TicketPruebas
{
    private static readonly DateTime CreatedAt = new(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc);

    internal static readonly Usuario Autor = Usuario.Create("Jane.Doe@contoso.com", "Jane Doe", CreatedAt);

    [Fact]
    public void Create_WithValidData_StartsOpenWithMatchingTimestamps()
    {
        var ticket = CreateTicket();

        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal(TicketEstado.Open, ticket.Status);
        Assert.Equal(TicketPrioridad.High, ticket.Priority);
        Assert.Equal(Autor.Id, ticket.CreatedById);
        Assert.Equal("jane.doe@contoso.com", ticket.CreatedBy.Email);
        Assert.Equal(CreatedAt, ticket.CreatedAt);
        Assert.Equal(CreatedAt, ticket.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abcd")]
    public void Create_WithInvalidTitle_ThrowsDomainValidationException(string title)
    {
        var exception = Assert.Throws<ExcepcionValidacionDominio>(() =>
            Ticket.Create(title, "A valid description", TicketPrioridad.Low, Autor, CreatedAt));

        Assert.Equal(nameof(Ticket.Title), exception.FieldName);
    }

    [Fact]
    public void Create_WithUndefinedPriority_ThrowsDomainValidationException()
    {
        var exception = Assert.Throws<ExcepcionValidacionDominio>(() =>
            Ticket.Create("Valid title", "A valid description", (TicketPrioridad)99, Autor, CreatedAt));

        Assert.Equal(nameof(Ticket.Priority), exception.FieldName);
    }

    [Theory]
    [InlineData(TicketEstado.Open, TicketEstado.InProgress)]
    [InlineData(TicketEstado.Open, TicketEstado.Closed)]
    [InlineData(TicketEstado.InProgress, TicketEstado.Open)]
    [InlineData(TicketEstado.InProgress, TicketEstado.Resolved)]
    [InlineData(TicketEstado.Resolved, TicketEstado.InProgress)]
    [InlineData(TicketEstado.Resolved, TicketEstado.Closed)]
    public void ChangeStatus_WithAllowedTransition_UpdatesStatusAndTimestamp(TicketEstado from, TicketEstado to)
    {
        var ticket = CreateTicketInStatus(from);
        var changedAt = CreatedAt.AddHours(5);

        ticket.ChangeStatus(to, changedAt);

        Assert.Equal(to, ticket.Status);
        Assert.Equal(changedAt, ticket.UpdatedAt);
    }

    [Theory]
    [InlineData(TicketEstado.Open, TicketEstado.Open)]
    [InlineData(TicketEstado.Open, TicketEstado.Resolved)]
    [InlineData(TicketEstado.InProgress, TicketEstado.Closed)]
    [InlineData(TicketEstado.Resolved, TicketEstado.Open)]
    [InlineData(TicketEstado.Closed, TicketEstado.Open)]
    [InlineData(TicketEstado.Closed, TicketEstado.InProgress)]
    public void ChangeStatus_WithForbiddenTransition_ThrowsAndKeepsState(TicketEstado from, TicketEstado to)
    {
        var ticket = CreateTicketInStatus(from);
        var updatedAtBefore = ticket.UpdatedAt;

        var exception = Assert.Throws<ExcepcionTransicionEstadoInvalida>(() => ticket.ChangeStatus(to, CreatedAt.AddDays(1)));

        Assert.Equal(from, exception.CurrentStatus);
        Assert.Equal(to, exception.RequestedStatus);
        Assert.Equal(from, ticket.Status);
        Assert.Equal(updatedAtBefore, ticket.UpdatedAt);
    }

    [Fact]
    public void UpdateDetails_OnOpenTicket_ReplacesFieldsAndTouchesUpdatedAt()
    {
        var ticket = CreateTicket();
        var updatedAt = CreatedAt.AddMinutes(30);

        ticket.UpdateDetails("New valid title", "A brand new description", TicketPrioridad.Critical, updatedAt);

        Assert.Equal("New valid title", ticket.Title);
        Assert.Equal("A brand new description", ticket.Description);
        Assert.Equal(TicketPrioridad.Critical, ticket.Priority);
        Assert.Equal(updatedAt, ticket.UpdatedAt);
        Assert.Equal(CreatedAt, ticket.CreatedAt);
    }

    [Fact]
    public void UpdateDetails_OnClosedTicket_ThrowsTicketClosedException()
    {
        var ticket = CreateTicketInStatus(TicketEstado.Closed);

        Assert.Throws<ExcepcionTicketCerrado>(() =>
            ticket.UpdateDetails("New valid title", "A brand new description", TicketPrioridad.Low, CreatedAt.AddDays(1)));
    }

    internal static Ticket CreateTicket() =>
        Ticket.Create("Laptop does not boot", "The laptop shows a black screen after login.", TicketPrioridad.High, Autor, CreatedAt);

    internal static Ticket CreateTicketInStatus(TicketEstado status)
    {
        var ticket = CreateTicket();
        var path = status switch
        {
            TicketEstado.InProgress => new[] { TicketEstado.InProgress },
            TicketEstado.Resolved => new[] { TicketEstado.InProgress, TicketEstado.Resolved },
            TicketEstado.Closed => new[] { TicketEstado.Closed },
            _ => Array.Empty<TicketEstado>()
        };

        foreach (var step in path)
        {
            ticket.ChangeStatus(step, CreatedAt.AddMinutes(1));
        }

        return ticket;
    }
}
