using System.Net;
using System.Net.Http.Json;
using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Tickets.Dtos;
using HelpDesk.Domain.Enumeraciones;
using HelpDesk.IntegrationTests.Infraestructura;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.IntegrationTests;

public sealed class TicketsEndpointsPruebas : IClassFixture<FabricaApiMesaAyuda>
{
    private readonly FabricaApiMesaAyuda _factory;
    private readonly HttpClient _client;

    public TicketsEndpointsPruebas(FabricaApiMesaAyuda factory)
    {
        _factory = factory;
        _client = factory.CreateAuthenticatedClient();
    }

    [Fact]
    public async Task GetTickets_WithoutXUserHeader_Returns401ProblemDetails()
    {
        var anonymousClient = _factory.CreateClient();

        var response = await anonymousClient.GetAsync("/api/tickets");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.ReadAsAsync<ProblemDetails>();
        Assert.Equal(401, problem.Status);
    }

    [Fact]
    public async Task GetTickets_WithMalformedXUserHeader_Returns401()
    {
        var client = _factory.CreateAuthenticatedClient("<script>alert(1)</script>");

        var response = await client.GetAsync("/api/tickets");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostTicket_WithValidBody_Returns201WithLocationAndCreatedByFromHeader()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets", new
        {
            title = "  Keyboard   not working  ",
            description = "The keyboard stopped responding after the update.",
            priority = "Low"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var ticket = await response.ReadAsAsync<TicketRespuesta>();
        Assert.Equal("Keyboard not working", ticket.Title);
        Assert.Equal(TicketEstado.Open, ticket.Status);
        Assert.Equal(ExtensionesClienteApi.DefaultUser, ticket.CreatedBy);
        Assert.Equal($"/api/tickets/{ticket.Id}", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task PostTicket_WithExtraFields_Returns400ToPreventOverposting()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets", new
        {
            title = "Overposting attempt",
            description = "Trying to force the status and the author.",
            priority = "High",
            status = "Closed",
            createdBy = "admin@contoso.com"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.ReadAsAsync<ValidationProblemDetails>();
        Assert.Equal("Se produjeron uno o más errores de validación.", problem.Title);
        Assert.Equal(["El campo 'status' no está permitido."], problem.Errors["status"]);
    }

    [Fact]
    public async Task PostTicket_WithInvalidFields_Returns400WithErrorsPerField()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets", new { title = "abc", description = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.ReadAsAsync<ValidationProblemDetails>();
        Assert.Contains("title", problem.Errors.Keys);
        Assert.Contains("description", problem.Errors.Keys);
        Assert.Contains("priority", problem.Errors.Keys);
        Assert.Equal(["El campo 'title' debe tener entre 5 y 120 caracteres. Se ingresaron 3."], problem.Errors["title"]);
        Assert.Equal(["El campo 'priority' es obligatorio."], problem.Errors["priority"]);
    }

    [Fact]
    public async Task PostTicket_WithNumericPriority_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets", new
        {
            title = "Numeric priority",
            description = "Priority must be sent as text.",
            priority = 3
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetTicket_WhenItDoesNotExist_Returns404()
    {
        var response = await _client.GetAsync($"/api/tickets/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.ReadAsAsync<ProblemDetails>();
        Assert.Equal(404, problem.Status);
    }

    [Fact]
    public async Task PutTicket_UpdatesMainFields()
    {
        var created = await _client.CreateTicketAsync("Old title for update");

        var response = await _client.PutAsJsonAsync($"/api/tickets/{created.Id}", new
        {
            title = "New title after update",
            description = "New description after the update.",
            priority = "Critical"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.ReadAsAsync<TicketRespuesta>();
        Assert.Equal("New title after update", updated.Title);
        Assert.Equal(TicketPrioridad.Critical, updated.Priority);
        Assert.True(updated.UpdatedAt >= created.UpdatedAt);
    }

    [Fact]
    public async Task PatchStatus_FollowsLifecycleAndRejectsInvalidTransitionsWith409()
    {
        var ticket = await _client.CreateTicketAsync("Lifecycle ticket");

        var invalid = await _client.ChangeStatusAsync(ticket.Id, "Resolved");
        Assert.Equal(HttpStatusCode.Conflict, invalid.StatusCode);

        var inProgress = await _client.ChangeStatusAsync(ticket.Id, "InProgress");
        Assert.Equal(HttpStatusCode.OK, inProgress.StatusCode);

        var resolved = await _client.ChangeStatusAsync(ticket.Id, "Resolved");
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);

        var closed = await _client.ChangeStatusAsync(ticket.Id, "Closed");
        var closedTicket = await closed.ReadAsAsync<TicketRespuesta>();
        Assert.Equal(TicketEstado.Closed, closedTicket.Status);
        Assert.Empty(closedTicket.AllowedStatusTransitions);

        var update = await _client.PutAsJsonAsync($"/api/tickets/{ticket.Id}", new
        {
            title = "Cannot edit closed",
            description = "Closed tickets are read only.",
            priority = "Low"
        });
        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
    }

    [Fact]
    public async Task PatchStatus_WithUnknownStatus_Returns400()
    {
        var ticket = await _client.CreateTicketAsync("Unknown status ticket");

        var response = await _client.ChangeStatusAsync(ticket.Id, "Deleted");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetTickets_FiltersSearchesPaginatesAndSorts()
    {
        var marker = Guid.NewGuid().ToString("N")[..8];
        await _client.CreateTicketAsync($"Search {marker} low", TicketPrioridad.Low);
        await _client.CreateTicketAsync($"Search {marker} critical", TicketPrioridad.Critical);
        var high = await _client.CreateTicketAsync($"Search {marker} high", TicketPrioridad.High);
        await _client.ChangeStatusAsync(high.Id, "InProgress");

        var byText = await _client.GetFromJsonAsync<ResultadoPaginado<TicketRespuesta>>(
            $"/api/tickets?q={marker.ToUpperInvariant()}&sortBy=Priority&sortDirection=Desc&pageSize=2",
            ExtensionesClienteApi.JsonOptions);

        Assert.NotNull(byText);
        Assert.Equal(3, byText.TotalCount);
        Assert.Equal(2, byText.TotalPages);
        Assert.Equal([TicketPrioridad.Critical, TicketPrioridad.High], byText.Items.Select(ticket => ticket.Priority));

        var byStatus = await _client.GetFromJsonAsync<ResultadoPaginado<TicketRespuesta>>(
            $"/api/tickets?q={marker}&status=InProgress",
            ExtensionesClienteApi.JsonOptions);

        Assert.Equal(high.Id, Assert.Single(byStatus!.Items).Id);
    }

    [Fact]
    public async Task GetTickets_WithInvalidPaging_Returns400()
    {
        var response = await _client.GetAsync("/api/tickets?page=0&pageSize=500");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.ReadAsAsync<ValidationProblemDetails>();
        Assert.Contains("page", problem.Errors.Keys);
        Assert.Contains("pageSize", problem.Errors.Keys);
    }

    [Fact]
    public async Task GetTickets_WithLikeWildcardsInQuery_TreatsThemAsLiterals()
    {
        var response = await _client.GetFromJsonAsync<ResultadoPaginado<TicketRespuesta>>(
            "/api/tickets?q=%25%25%25",
            ExtensionesClienteApi.JsonOptions);

        Assert.Equal(0, response!.TotalCount);
    }

    [Fact]
    public async Task Health_IsAnonymous()
    {
        var response = await _factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
