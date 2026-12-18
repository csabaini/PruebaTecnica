using System.Text;

namespace HelpDesk.Application.Comun.Validacion;

public static class SanitizadorEntrada
{
    public static string? NormalizeSingleLine(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var builder = new StringBuilder(value.Length);
        var previousWasWhitespace = false;

        foreach (var character in value.Trim())
        {
            if (char.IsWhiteSpace(character))
            {
                if (!previousWasWhitespace)
                {
                    builder.Append(' ');
                }

                previousWasWhitespace = true;
                continue;
            }

            builder.Append(character);
            previousWasWhitespace = false;
        }

        return builder.ToString();
    }

    public static string? NormalizeMultiLine(string? value) =>
        value?.Replace("\r\n", "\n").Replace('\r', '\n').Trim();

    public static bool ContainsForbiddenCharacters(string? value, bool allowLineBreaks)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        foreach (var character in value)
        {
            if (allowLineBreaks && (character == '\n' || character == '\t'))
            {
                continue;
            }

            if (char.IsControl(character) || IsBidirectionalControl(character))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsBidirectionalControl(char character) =>
        character is >= '‪' and <= '‮' or >= '⁦' and <= '⁩';
}
