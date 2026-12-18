using System.Net;
using System.Net.Http.Json;
using HelpDesk.Application.Comentarios.Dtos;
using HelpDesk.IntegrationTests.Infraestructura;

namespace HelpDesk.IntegrationTests;

public sealed class ComentariosEndpointsPruebas : IClassFixture<FabricaApiMesaAyuda>
{
    private readonly FabricaApiMesaAyuda _factory;
    private readonly HttpClient _client;

    public ComentariosEndpointsPruebas(FabricaApiMesaAyuda factory)
    {
        _factory = factory;
        _client = factory.CreateAuthenticatedClient();
    }

    [Fact]
    public async Task PostAndGetComments_ReturnsCommentsInChronologicalOrder()
    {
        var ticket = await _client.CreateTicketAsync("Ticket with comments");
        var agentClient = _factory.CreateAuthenticatedClient("Agente.007@Contoso.com");

        var first = await _client.PostAsJsonAsync($"/api/tickets/{ticket.Id}/comments", new { text = "First comment" });
        var second = await agentClient.PostAsJsonAsync($"/api/tickets/{ticket.Id}/comments", new { text = "Second comment" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);

        var comments = await _client.GetFromJsonAsync<List<ComentarioRespuesta>>(
            $"/api/tickets/{ticket.Id}/comments",
            ExtensionesClienteApi.JsonOptions);

        Assert.NotNull(comments);
        Assert.Equal(["First comment", "Second comment"], comments.Select(comment => comment.Text));
        Assert.Equal([ExtensionesClienteApi.DefaultUser, "agente.007@contoso.com"], comments.Select(comment => comment.CreatedBy));
        Assert.Equal(["Tester", "Agente 007"], comments.Select(comment => comment.CreatedByName));
    }

    [Fact]
    public async Task PostComment_OnUnknownTicket_Returns404()
    {
        var response = await _client.PostAsJsonAsync($"/api/tickets/{Guid.NewGuid()}/comments", new { text = "Hello" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetComments_OnUnknownTicket_Returns404()
    {
        var response = await _client.GetAsync($"/api/tickets/{Guid.NewGuid()}/comments");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostComment_WithInvalidText_Returns400()
    {
        var ticket = await _client.CreateTicketAsync("Ticket invalid comment");

        var response = await _client.PostAsJsonAsync($"/api/tickets/{ticket.Id}/comments", new { text = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostComment_OnClosedTicket_Returns409()
    {
        var ticket = await _client.CreateTicketAsync("Ticket closed comment");
        await _client.ChangeStatusAsync(ticket.Id, "Closed");

        var response = await _client.PostAsJsonAsync($"/api/tickets/{ticket.Id}/comments", new { text = "Is anyone there?" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
