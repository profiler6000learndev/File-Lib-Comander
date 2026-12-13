namespace FileLibComander.Core.Services;

// Liest den neuesten Eintrag aus der ChangeLog-Datei: den ersten Abschnitt, der mit "## " beginnt.
public static class ChangeLogParser
{
    public static string LatestEntry(string changelog)
    {
        var lines = changelog.Replace("\r\n", "\n").Split('\n');
        var start = Array.FindIndex(lines, l => l.StartsWith("## ", StringComparison.Ordinal));
        if (start < 0)
        {
            return string.Empty;
        }

        var next = Array.FindIndex(lines, start + 1, l => l.StartsWith("## ", StringComparison.Ordinal));
        var end = next < 0 ? lines.Length : next;
        return string.Join('\n', lines[start..end]).Trim();
    }
}
