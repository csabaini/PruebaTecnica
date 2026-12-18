using HelpDesk.Domain.Entidades;
using HelpDesk.Domain.Enumeraciones;
using HelpDesk.Domain.Excepciones;

namespace HelpDesk.UnitTests.Dominio;

public sealed class ComentarioPruebas
{
    private static readonly DateTime Now = new(2026, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    private static readonly Usuario Agente = Usuario.Create("agent@contoso.com", "Agente Soporte", Now);

    [Fact]
    public void Create_OnOpenTicket_LinksCommentToTicket()
    {
        var ticket = TicketPruebas.CreateTicket();

        var comment = Comentario.Create(ticket, "Looking into it", Agente, Now);

        Assert.NotEqual(Guid.Empty, comment.Id);
        Assert.Equal(ticket.Id, comment.TicketId);
        Assert.Equal("Looking into it", comment.Text);
        Assert.Equal(Agente.Id, comment.CreatedById);
        Assert.Equal("agent@contoso.com", comment.CreatedBy.Email);
        Assert.Equal(Now, comment.CreatedAt);
    }

    [Fact]
    public void Create_OnClosedTicket_ThrowsTicketClosedException()
    {
        var ticket = TicketPruebas.CreateTicketInStatus(TicketEstado.Closed);

        Assert.Throws<ExcepcionTicketCerrado>(() => Comentario.Create(ticket, "Too late", Agente, Now));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    public void Create_WithInvalidText_ThrowsDomainValidationException(string text)
    {
        var ticket = TicketPruebas.CreateTicket();

        var exception = Assert.Throws<ExcepcionValidacionDominio>(() => Comentario.Create(ticket, text, Agente, Now));

        Assert.Equal(nameof(Comentario.Text), exception.FieldName);
    }
}
