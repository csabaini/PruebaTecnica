using HelpDesk.Application.Comun.Excepciones;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Application.Tickets.Dtos;
using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.UnitTests.Aplicacion.Validacion;

public sealed class ValidacionCrearTicketSolicitudPruebas
{
    [Fact]
    public void EnsureValid_WithValidRequest_DoesNotThrow()
    {
        ValidadorSolicitud.EnsureValid(ValidRequest());
    }

    [Fact]
    public void EnsureValid_WithTitleTooShortAfterTrimming_FailsOnTitle()
    {
        var errors = ValidationErrors(ValidRequest() with { Title = "   abc     " });

        var error = Assert.Single(errors);
        Assert.Equal("title", error.Key);
    }

    [Fact]
    public void EnsureValid_WithWhitespaceOnlyTitle_ReportsRequiredOnce()
    {
        var errors = ValidationErrors(ValidRequest() with { Title = "     " });

        Assert.Equal(["El campo 'title' es obligatorio."], errors["title"]);
    }

    [Fact]
    public void EnsureValid_WithTitleLongerThanMaximum_FailsOnTitle()
    {
        var errors = ValidationErrors(ValidRequest() with { Title = new string('a', 121) });

        Assert.Contains("title", errors.Keys);
    }

    [Fact]
    public void EnsureValid_WithControlCharacterInTitle_FailsOnTitle()
    {
        var errors = ValidationErrors(ValidRequest() with { Title = "Bad\u0000title" });

        Assert.Contains("title", errors.Keys);
    }

    [Fact]
    public void EnsureValid_WithMultiLineDescription_DoesNotThrow()
    {
        ValidadorSolicitud.EnsureValid(ValidRequest() with { Description = "Step 1: open app\r\nStep 2: it crashes" });
    }

    [Fact]
    public void EnsureValid_WithoutPriority_FailsOnPriority()
    {
        var errors = ValidationErrors(ValidRequest() with { Priority = null });

        Assert.Equal(["El campo 'priority' es obligatorio."], errors["priority"]);
    }

    [Fact]
    public void EnsureValid_WithUndefinedPriority_FailsOnPriority()
    {
        var errors = ValidationErrors(ValidRequest() with { Priority = (TicketPrioridad)42 });

        Assert.Contains("priority", errors.Keys);
    }

    [Fact]
    public void EnsureValid_WithEmptyRequest_ReportsEveryMissingField()
    {
        var errors = ValidationErrors(new CrearTicketSolicitud());

        Assert.Equal(["title", "description", "priority"], errors.Keys);
    }

    private static IReadOnlyDictionary<string, string[]> ValidationErrors(CrearTicketSolicitud request) =>
        Assert.Throws<ExcepcionValidacionSolicitud>(() => ValidadorSolicitud.EnsureValid(request)).Errors;

    private static CrearTicketSolicitud ValidRequest() => new()
    {
        Title = "Monitor flickers",
        Description = "The external monitor flickers when connected via HDMI.",
        Priority = TicketPrioridad.Medium
    };
}
