using HelpDesk.Application.Comun.Validacion;

namespace HelpDesk.UnitTests.Aplicacion;

public sealed class SanitizadorEntradaPruebas
{
    [Theory]
    [InlineData("  Printer   jammed  ", "Printer jammed")]
    [InlineData("Line\tbreak\nhere", "Line break here")]
    [InlineData("", "")]
    public void NormalizeSingleLine_TrimsAndCollapsesWhitespace(string input, string expected)
    {
        Assert.Equal(expected, SanitizadorEntrada.NormalizeSingleLine(input));
    }

    [Fact]
    public void NormalizeSingleLine_WithNull_ReturnsNull()
    {
        Assert.Null(SanitizadorEntrada.NormalizeSingleLine(null));
    }

    [Fact]
    public void NormalizeMultiLine_UnifiesLineEndingsAndTrims()
    {
        Assert.Equal("first\nsecond\nthird", SanitizadorEntrada.NormalizeMultiLine("  first\r\nsecond\rthird  "));
    }

    [Theory]
    [InlineData("plain text", false, false)]
    [InlineData("with\nnew line", true, false)]
    [InlineData("with\nnew line", false, true)]
    [InlineData("bell\u0007char", true, true)]
    [InlineData("null\u0000char", true, true)]
    [InlineData("bidi‮override", true, true)]
    public void ContainsForbiddenCharacters_DetectsControlCharacters(string input, bool allowLineBreaks, bool expected)
    {
        Assert.Equal(expected, SanitizadorEntrada.ContainsForbiddenCharacters(input, allowLineBreaks));
    }
}
