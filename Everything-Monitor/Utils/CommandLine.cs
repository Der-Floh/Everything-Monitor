using System.Text;

namespace EverythingMonitor.Utils;

/// <summary>Quotes an argument so that CommandLineToArgvW gives back exactly the same text.</summary>
internal static class CommandLine
{
    private static readonly char[] CharsRequiringQuotes = [' ', '\t', '\n', '\v', '"'];

    public static string Quote(string argument)
    {
        if (argument.Length > 0 && argument.IndexOfAny(CharsRequiringQuotes) < 0)
            return argument;

        var quoted = new StringBuilder(argument.Length + 2).Append('"');
        var backslashes = 0;
        foreach (var c in argument)
        {
            if (c == '\\')
            {
                backslashes++;
                continue;
            }

            quoted.Append('\\', c == '"' ? backslashes * 2 + 1 : backslashes).Append(c);
            backslashes = 0;
        }

        return quoted.Append('\\', backslashes * 2).Append('"').ToString();
    }
}
