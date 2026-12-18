using System.Net;
using HelpDesk.Application.Abstracciones;
using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Tickets;
using HelpDesk.Domain.Entidades;
using HelpDesk.IntegrationTests.Infraestructura;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.IntegrationTests;

public sealed class ManejoErroresPruebas : IClassFixture<FabricaApiMesaAyuda>
{
    private const string SecretMessage = "Database password is P@ssw0rd";

    private readonly FabricaApiMesaAyuda _factory;

    public ManejoErroresPruebas(FabricaApiMesaAyuda factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task UnexpectedException_Returns500ProblemDetailsWithoutInternalDetails()
    {
        var client = _factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.AddScoped<ITicketRepositorio, TicketRepositorioConFallas>()))
            .CreateClient();
        client.DefaultRequestHeaders.Add("X-User", ExtensionesClienteApi.DefaultUser);

        var response = await client.GetAsync($"/api/tickets/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(SecretMessage, body);
        var problem = await response.ReadAsAsync<ProblemDetails>();
        Assert.Equal(500, problem.Status);
        Assert.Equal("Error inesperado", problem.Title);
        Assert.True(problem.Extensions.ContainsKey("traceId"));
    }

    [Fact]
    public async Task RequestWithoutUserHeader_Returns401WithMessageInSpanish()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/tickets");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.ReadAsAsync<ProblemDetails>();
        Assert.Equal("No autorizado", problem.Title);
        Assert.Equal("El encabezado X-User es obligatorio.", problem.Detail);
    }

    [Fact]
    public async Task RequestWithNonEmailUserHeader_Returns401()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-User", "agente007");

        var response = await client.GetAsync("/api/tickets");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.ReadAsAsync<ProblemDetails>();
        Assert.Equal("El encabezado X-User debe ser un correo electrónico válido.", problem.Detail);
    }

    [Fact]
    public async Task MalformedJson_Returns400WithMessageInSpanish()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-User", ExtensionesClienteApi.DefaultUser);

        var response = await client.PostAsync(
            "/api/tickets",
            new StringContent("{\"title\":", System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.ReadAsAsync<ValidationProblemDetails>();
        Assert.Contains("El cuerpo de la solicitud no es un JSON válido.", problem.Errors.SelectMany(pair => pair.Value));
    }

    private sealed class TicketRepositorioConFallas : ITicketRepositorio
    {
        public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            throw new InvalidOperationException(SecretMessage);

        public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
            throw new InvalidOperationException(SecretMessage);

        public Task<ResultadoPaginado<Ticket>> SearchAsync(CriteriosBusquedaTicket criteria, CancellationToken cancellationToken) =>
            throw new InvalidOperationException(SecretMessage);

        public void Add(Ticket ticket) => throw new InvalidOperationException(SecretMessage);
    }
}
