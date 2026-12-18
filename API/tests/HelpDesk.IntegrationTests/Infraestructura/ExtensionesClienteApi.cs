using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Application.Tickets.Dtos;
using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.IntegrationTests.Infraestructura;

public static class ExtensionesClienteApi
{
    public const string DefaultUser = "tester@contoso.com";

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static HttpClient CreateAuthenticatedClient(this FabricaApiMesaAyuda factory, string user = DefaultUser)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-User", user);
        return client;
    }

    public static async Task<TicketRespuesta> CreateTicketAsync(
        this HttpClient client,
        string title,
        TicketPrioridad priority = TicketPrioridad.Medium,
        string description = "Description long enough for validation.")
    {
        var response = await client.PostAsJsonAsync(
            "/api/tickets",
            new { title, description, priority = priority.ToString() });

        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TicketRespuesta>(JsonOptions))!;
    }

    public static Task<HttpResponseMessage> ChangeStatusAsync(this HttpClient client, Guid ticketId, string status) =>
        client.PatchAsJsonAsync($"/api/tickets/{ticketId}/status", new { status });

    public static async Task<T> ReadAsAsync<T>(this HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
}
