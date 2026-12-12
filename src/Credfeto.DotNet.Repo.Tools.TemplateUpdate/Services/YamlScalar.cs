using System;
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
    private const char ReplacementCharacter = (char)0xFFFD;

    public static string DoubleQuoted(string value)
    {
        StringBuilder builder = new StringBuilder(capacity: value.Length + 2).Append(Quote);

        ReadOnlySpan<char> remaining = value;

        while (!remaining.IsEmpty)
        {
            if (StartsWithSurrogatePair(remaining))
            {
                builder = builder.Append(remaining[..2]);
                remaining = remaining[2..];
            }
            else
            {
                builder = AppendEscaped(builder: builder, character: remaining[0]);
                remaining = remaining[1..];
            }
        }

        return builder.Append(Quote).ToString();
    }

    private static bool StartsWithSurrogatePair(in ReadOnlySpan<char> text)
    {
        return text.Length >= 2 && char.IsSurrogatePair(highSurrogate: text[0], lowSurrogate: text[1]);
    }

    private static StringBuilder AppendEscaped(StringBuilder builder, char character)
    {
        if (character is Quote or Backslash)
        {
            return builder.Append(Backslash).Append(character);
        }

        if (char.IsSurrogate(character))
        {
            // A surrogate reaching here is unpaired (pairs are copied whole). UTF-8 cannot encode it raw, and libyaml
            // (so Ruby Psych and Dependabot) rejects a \u escape in the surrogate range, so substitute U+FFFD instead.
            return AppendCodePointEscape(builder: builder, character: ReplacementCharacter);
        }

        if (MustEscapeAsCodePoint(character))
        {
            return AppendCodePointEscape(builder: builder, character: character);
        }

        return builder.Append(character);
    }

    private static StringBuilder AppendCodePointEscape(StringBuilder builder, char character)
    {
        return builder
            .Append(Backslash)
            .Append('u')
            .Append(((int)character).ToString(format: "X4", provider: CultureInfo.InvariantCulture));
    }

    private static bool MustEscapeAsCodePoint(char character)
    {
        // YAML treats U+2028/U+2029 as line breaks and U+FEFF as a byte order mark, none of which survive unescaped inside a scalar.
        return char.IsControl(character) || character is LineSeparator or ParagraphSeparator or ByteOrderMark;
    }
}
