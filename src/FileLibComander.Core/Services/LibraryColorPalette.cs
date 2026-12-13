namespace FileLibComander.Core.Services;

// Farbraster für die Hintergrundfarbe einer Library: 12 Spalten (Farbton) x 12 Zeilen (Helligkeit).
public static class LibraryColorPalette
{
    public const string InkHex = "#1C2320"; // Ink.Tinte
    public const string WhiteHex = "#FFFFFF";

    private const int Columns = 12;
    private const int Rows = 12;

    public static IReadOnlyList<string> Colors { get; } = Build();

    // Schriftfarbe für eine Hintergrundfarbe: Tinte oder Weiß, je nachdem welcher Kontrast größer ist.
    public static string TextColorFor(string backgroundHex)
    {
        var background = RelativeLuminance(backgroundHex);
        var ink = RelativeLuminance(InkHex);
        var contrastWithInk = (background + 0.05) / (ink + 0.05);
        var contrastWithWhite = 1.05 / (background + 0.05);
        return contrastWithInk >= contrastWithWhite ? InkHex : WhiteHex;
    }

    // Felder, die für eine Kategorie in einer Library mit dieser Farbe nicht gewählt werden dürfen:
    // die Farbe selbst und ihre Nachbarn im Raster. Der Farbkreis (Spalten) schließt sich am Rand.
    public static IReadOnlySet<string> BlockedAround(string hex)
    {
        var blocked = new HashSet<string>();
        var index = Colors.ToList().IndexOf(hex);
        if (index < 0)
        {
            return blocked;
        }

        var row = index / Columns;
        var column = index % Columns;
        for (var r = row - 1; r <= row + 1; r++)
        {
            if (r < 0 || r >= Rows)
            {
                continue;
            }
            for (var c = column - 1; c <= column + 1; c++)
            {
                blocked.Add(Colors[r * Columns + (c + Columns) % Columns]);
            }
        }
        return blocked;
    }

    private static IReadOnlyList<string> Build()
    {
        var colors = new List<string>(Columns * Rows);
        for (var row = 0; row < Rows; row++)
        {
            // Zeilen von hell nach dunkel, Spalten als Farbkreis.
            var lightness = 0.92 - row * (0.72 / (Rows - 1));
            for (var column = 0; column < Columns; column++)
            {
                colors.Add(HslToHex(column * 360.0 / Columns, 0.55, lightness));
            }
        }
        return colors;
    }

    private static string HslToHex(double hue, double saturation, double lightness)
    {
        var chroma = (1 - Math.Abs(2 * lightness - 1)) * saturation;
        var section = hue / 60.0;
        var x = chroma * (1 - Math.Abs(section % 2 - 1));
        var m = lightness - chroma / 2;
        var (r, g, b) = section switch
        {
            < 1 => (chroma, x, 0.0),
            < 2 => (x, chroma, 0.0),
            < 3 => (0.0, chroma, x),
            < 4 => (0.0, x, chroma),
            < 5 => (x, 0.0, chroma),
            _ => (chroma, 0.0, x),
        };
        return $"#{ToByte(r + m):X2}{ToByte(g + m):X2}{ToByte(b + m):X2}";
    }

    private static byte ToByte(double channel) => (byte)Math.Round(Math.Clamp(channel, 0, 1) * 255);

    // Relative Leuchtdichte nach WCAG (Wert 0 bis 1).
    private static double RelativeLuminance(string hex)
    {
        static double Linear(int value)
        {
            var c = value / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        var r = Convert.ToInt32(hex.Substring(1, 2), 16);
        var g = Convert.ToInt32(hex.Substring(3, 2), 16);
        var b = Convert.ToInt32(hex.Substring(5, 2), 16);
        return 0.2126 * Linear(r) + 0.7152 * Linear(g) + 0.0722 * Linear(b);
    }
}
