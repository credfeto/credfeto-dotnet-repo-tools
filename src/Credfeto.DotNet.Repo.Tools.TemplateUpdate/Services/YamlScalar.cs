using System.Globalization;
using System.Text;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;

internal static class YamlScalar
{
    private const char Quote = '"';
    private const char Backslash = '\\';
    private const char LineSeparator = (char)0x2028;
    private const char ParagraphSeparator = (char)0x2029;
    private const char ByteOrderMark = (char)0xFEFF;

    public static string DoubleQuoted(string value)
    {
        StringBuilder builder = new StringBuilder(capacity: value.Length + 2).Append(Quote);

        foreach (char character in value)
        {
            builder = AppendEscaped(builder: builder, character: character);
        }

        return builder.Append(Quote).ToString();
    }

    private static StringBuilder AppendEscaped(StringBuilder builder, char character)
    {
        if (character is Quote or Backslash)
        {
            return builder.Append(Backslash).Append(character);
        }

        if (MustEscapeAsCodePoint(character))
        {
            return builder
                .Append(Backslash)
                .Append('u')
                .Append(((int)character).ToString(format: "X4", provider: CultureInfo.InvariantCulture));
        }

        return builder.Append(character);
    }

    private static bool MustEscapeAsCodePoint(char character)
    {
        // YAML treats U+2028/U+2029 as line breaks and U+FEFF as a byte order mark, none of which survive unescaped inside a scalar.
        return char.IsControl(character) || character is LineSeparator or ParagraphSeparator or ByteOrderMark;
    }
}
