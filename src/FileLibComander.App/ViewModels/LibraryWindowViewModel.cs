using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileLibComander.App.Services;
using FileLibComander.Core.Models;
using FileLibComander.Core.Services;

namespace FileLibComander.App.ViewModels;

// Eine Zeile der Kategorie-Tabelle: eine Datei oder ein Ordner. Links ein Balken pro Kategorie, zu der er gehört.
public sealed record LibraryRow(string Name, string Origin, string Size, string Created, string Modified, string Type,
    IReadOnlyList<SolidColorBrush> Bars, string FullPath);

// Daten beim Ziehen einer Zeile innerhalb der Library: Herkunftskategorie und Pfade.
public sealed record LibraryDragData(CategoryItem Source, IReadOnlyList<string> Paths);

// Library-Fenster: gleicher Aufbau wie das Explorer-Fenster, Hintergrund in der gewählten Farbe.
// Kategorien und Zuordnungen werden nur im Speicher gehalten, bis zum Speichern über Datei > Alles speichern.
public partial class LibraryWindowViewModel : ObservableObject
{
    public const string DefaultBackgroundHex = "#F2F3EF"; // Base.Papier

    private readonly IDialogService _dialogs;

    public LibraryWindowViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;
    }

    [ObservableProperty]
    private string _libraryName = "Library";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Background), nameof(TextBrush))]
    private string _backgroundHex = DefaultBackgroundHex;

    public SolidColorBrush Background => HexBrush.From(BackgroundHex);

    public SolidColorBrush TextBrush => HexBrush.From(LibraryColorPalette.TextColorFor(BackgroundHex));

    // Alle Kategorien als Felder oben im Fenster.
    public ObservableCollection<CategoryItem> Categories { get; } = new();

    // Die markierten Kategorien unten im Fenster, je mit Tabelle ihrer Einträge.
    public ObservableCollection<CategoryItem> ShownCategories { get; } = new();

    // Solange keine Kategorie markiert ist, zeigt das Fenster einen Hinweis.
    public bool IsEmpty => ShownCategories.Count == 0;

    // Wurzel der Library; Ordnerwechsel folgt in einem eigenen Schritt.
    public string PathText => "Wurzel der Library";

    // Eine Library aus einer gespeicherten Datei aufbauen.
    public static LibraryWindowViewModel FromDocument(LibraryDocument document, IDialogService dialogs)
    {
        var library = new LibraryWindowViewModel(dialogs)
        {
            LibraryName = document.Name,
            BackgroundHex = document.ColorHex,
        };
        foreach (var category in document.Categories)
        {
            library.AddCategory(new CategoryItem(category.Name, category.ColorHex, category.FilePaths));
        }
        return library;
    }

    // Inhalt der Library für das Speichern als Datei.
    public LibraryDocument ToDocument() =>
        new(LibraryName, BackgroundHex,
            Categories.Select(c => new LibraryCategory(c.Name, c.ColorHex, c.FilePaths.ToList())).ToList());

    [RelayCommand]
    private void GoUp()
    {
    }

    [RelayCommand]
    private void Refresh() => RebuildAllRows();

    // Dateien und Ordner aus dem Explorer auf eine Kategorie: nur logisch zugeordnet, auf dem Datenträger
    // bleibt alles, wo es ist. Ein Eintrag kann in mehreren Kategorien stehen.
    public void AddFromExplorer(CategoryItem target, IEnumerable<string> paths) =>
        Add(target, paths.Where(p => File.Exists(p) || Directory.Exists(p)));

    // Einträge innerhalb der Library von einer Kategorie in eine andere verschieben (nur die Zuordnung).
    // Nachfragen: verschieben (nur in die Zielkategorie) oder in beiden Kategorien belassen.
    public void MoveToCategory(CategoryItem source, CategoryItem target, IEnumerable<string> paths)
    {
        if (ReferenceEquals(source, target))
        {
            return;
        }
        var list = paths.ToList();
        if (list.Count == 0)
        {
            return;
        }

        var choice = _dialogs.AskChoice(
            "Eintrag verschieben",
            $"{list.Count} Eintrag/Einträge von \"{source.Name}\" nach \"{target.Name}\" verschieben?\n\n" +
            "Oder sollen sie zu beiden Kategorien gehören?",
            new[] { "Verschieben", "Zu beiden Kategorien" });
        if (choice is null)
        {
            return;
        }

        if (choice == 0)
        {
            foreach (var path in list)
            {
                source.FilePaths.Remove(path);
            }
        }
        Add(target, list);
    }

    private void Add(CategoryItem target, IEnumerable<string> paths)
    {
        foreach (var path in paths)
        {
            if (!target.FilePaths.Contains(path))
            {
                target.FilePaths.Add(path);
            }
        }
        RebuildAllRows();
    }

    // Neue Kategorie: Name und Farbe abfragen. Gesperrt sind die Farbe der Library und ihre Nachbarn.
    [RelayCommand]
    public void NewCategory()
    {
        var blocked = LibraryColorPalette.BlockedAround(BackgroundHex);
        var result = _dialogs.AskNameAndColor("Neue Kategorie", "Name der Kategorie festlegen", blocked);
        if (result is null)
        {
            return;
        }
        AddCategory(new CategoryItem(result.Name, result.ColorHex));
    }

    // Kategorie markieren: alle Kategorien der Library markieren.
    [RelayCommand]
    private void MarkCategory()
    {
        foreach (var category in Categories)
        {
            category.IsSelected = true;
        }
    }

    // Klick auf ein Kategorie-Feld: markieren oder Markierung aufheben.
    [RelayCommand]
    private void SelectCategory(CategoryItem? category)
    {
        if (category is not null)
        {
            category.IsSelected = !category.IsSelected;
        }
    }

    // Kategorie löschen: alle markierten Kategorien nach Rückfrage entfernen.
    // Die Einträge selbst bleiben unverändert, sie sind nur nicht mehr in dieser Kategorie.
    [RelayCommand]
    private void DeleteCategory()
    {
        var selected = Categories.Where(c => c.IsSelected).ToList();
        if (selected.Count == 0)
        {
            return;
        }
        if (!_dialogs.Confirm($"{selected.Count} Kategorie(n) löschen?", "Löschen"))
        {
            return;
        }
        foreach (var category in selected)
        {
            category.SelectionChanged -= RefreshShown;
            Categories.Remove(category);
        }
        RebuildAllRows();
        RefreshShown();
    }

    private void AddCategory(CategoryItem category)
    {
        category.SelectionChanged += RefreshShown;
        Categories.Add(category);
        RebuildAllRows();
    }

    private void RebuildAllRows()
    {
        foreach (var category in Categories)
        {
            category.RebuildRows(Categories);
        }
    }

    // Unten zeigt das Fenster genau die markierten Kategorien.
    private void RefreshShown()
    {
        ShownCategories.Clear();
        foreach (var category in Categories.Where(c => c.IsSelected))
        {
            ShownCategories.Add(category);
        }
        OnPropertyChanged(nameof(IsEmpty));
    }
}
