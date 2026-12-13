using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using FileLibComander.App.Services;
using FileLibComander.Core.Services;

namespace FileLibComander.App.ViewModels;

// Eine Kategorie einer Library: ein farbiges Feld im Library-Fenster. Ist sie markiert, zeigt das Fenster
// unten ihren Farbbalken mit dem Namen und eine Tabelle ihrer Einträge.
public partial class CategoryItem : ObservableObject
{
    public CategoryItem(string name, string colorHex, IEnumerable<string>? paths = null)
    {
        Name = name;
        ColorHex = colorHex;
        Background = HexBrush.From(colorHex);
        TextBrush = HexBrush.From(LibraryColorPalette.TextColorFor(colorHex));
        FilePaths = paths?.ToList() ?? new List<string>();
    }

    // Wird ausgelöst, wenn die Markierung wechselt (die Library aktualisiert dann die unteren Bereiche).
    public event Action? SelectionChanged;

    public string Name { get; }

    public string ColorHex { get; }

    public SolidColorBrush Background { get; }

    public SolidColorBrush TextBrush { get; }

    // Pfade der Einträge in dieser Kategorie: Dateien und Ordner (samt Unterstruktur).
    // Die Einträge bleiben auf dem Datenträger unverändert. Ein Eintrag kann in mehreren Kategorien stehen.
    public List<string> FilePaths { get; }

    // Tabellenzeilen der Einträge dieser Kategorie.
    public ObservableCollection<LibraryRow> Rows { get; } = new();

    [ObservableProperty]
    private bool _isSelected;

    partial void OnIsSelectedChanged(bool value) => SelectionChanged?.Invoke();

    // Zeilen neu aufbauen. Jeder Eintrag bekommt einen Balken pro Kategorie, zu der er gehört.
    public void RebuildRows(IEnumerable<CategoryItem> allCategories)
    {
        var categories = allCategories.ToList();
        Rows.Clear();
        foreach (var path in FilePaths)
        {
            var bars = categories
                .Where(c => c.FilePaths.Contains(path))
                .Select(c => c.Background)
                .ToList();
            Rows.Add(RowFor(path, bars));
        }
    }

    private static LibraryRow RowFor(string path, IReadOnlyList<SolidColorBrush> bars)
    {
        if (Directory.Exists(path))
        {
            var dir = new DirectoryInfo(path);
            return new LibraryRow(
                dir.Name,
                dir.Parent?.FullName ?? string.Empty,
                string.Empty,
                dir.CreationTime.ToString("g", CultureInfo.CurrentCulture),
                dir.LastWriteTime.ToString("g", CultureInfo.CurrentCulture),
                "Ordner",
                bars,
                path);
        }

        var info = new FileInfo(path);
        if (!info.Exists)
        {
            return new LibraryRow(Path.GetFileName(path), Path.GetDirectoryName(path) ?? string.Empty,
                "fehlt", string.Empty, string.Empty, string.Empty, bars, path);
        }
        return new LibraryRow(
            info.Name,
            info.DirectoryName ?? string.Empty,
            SizeFormatter.Format(info.Length),
            info.CreationTime.ToString("g", CultureInfo.CurrentCulture),
            info.LastWriteTime.ToString("g", CultureInfo.CurrentCulture),
            info.Extension.Length == 0 ? "Datei" : info.Extension.TrimStart('.').ToUpperInvariant() + "-Datei",
            bars,
            path);
    }
}
