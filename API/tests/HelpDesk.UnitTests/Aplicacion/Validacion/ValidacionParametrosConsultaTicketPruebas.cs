using HelpDesk.Application.Comun.Excepciones;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Application.Tickets.Dtos;

namespace HelpDesk.UnitTests.Aplicacion.Validacion;

public sealed class ValidacionParametrosConsultaTicketPruebas
{
    [Fact]
    public void EnsureValid_WithNoParameters_DoesNotThrow()
    {
        ValidadorSolicitud.EnsureValid(new ParametrosConsultaTicket());
    }

    [Theory]
    [InlineData(0, 10, "page")]
    [InlineData(1, 0, "pageSize")]
    [InlineData(1, 101, "pageSize")]
    public void EnsureValid_WithOutOfRangePaging_Fails(int page, int pageSize, string expectedField)
    {
        var exception = Assert.Throws<ExcepcionValidacionSolicitud>(() =>
            ValidadorSolicitud.EnsureValid(new ParametrosConsultaTicket { Page = page, PageSize = pageSize }));

        Assert.Contains(expectedField, exception.Errors.Keys);
    }

    [Fact]
    public void EnsureValid_WithSearchTextTooLong_FailsOnQ()
    {
        var exception = Assert.Throws<ExcepcionValidacionSolicitud>(() =>
            ValidadorSolicitud.EnsureValid(new ParametrosConsultaTicket { Q = new string('x', 101) }));

        Assert.Contains("q", exception.Errors.Keys);
    }
}
