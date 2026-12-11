namespace FileLibComander.Core.Services;

public static class SizeFormatter
{
    private static readonly string[] Units = ["B", "KB", "MB", "GB", "TB"];

    // Formatiert Bytes lesbar, z. B. 1536 -> "1,5 KB".
    public static string Format(long bytes)
    {
        double value = bytes;
        int unit = 0;
        while (value >= 1024 && unit < Units.Length - 1)
        {
            value /= 1024;
            unit++;
        }
        return unit == 0
            ? $"{bytes} {Units[0]}"
            : $"{value.ToString("0.0", System.Globalization.CultureInfo.CurrentCulture)} {Units[unit]}";
    }
}
