using System.Windows.Media;

namespace FileLibComander.App.Services;

// Wandelt "#RRGGBB" in einen eingefrorenen Pinsel um.
public static class HexBrush
{
    public static SolidColorBrush From(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}
