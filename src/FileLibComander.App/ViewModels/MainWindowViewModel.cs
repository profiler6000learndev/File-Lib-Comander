using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileLibComander.App.Services;
using FileLibComander.Core.Models;
using FileLibComander.Core.Services;

namespace FileLibComander.App.ViewModels;

public enum WindowKind
{
    Explorer,
    Library
}

// Ein Fenster in der Fensterfläche. Der Titel ändert sich, sobald eine Library benannt ist.
public partial class OpenWindowItem : ObservableObject
{
    public OpenWindowItem(WindowKind kind, object content, string title)
    {
        Kind = kind;
        Content = content;
        _title = title;
    }

    public WindowKind Kind { get; }

    [ObservableProperty]
    private string _title;

    // Inhalt des Fensters: ExplorerWindowViewModel oder LibraryWindowViewModel.
    public object Content { get; }
}

public partial class MainWindowViewModel : ObservableObject
{
    public const int MaxWindows = 4;

    private readonly IFileSystemService _fileSystem;
    private readonly IDialogService _dialogs;

    public MainWindowViewModel() : this(new FileSystemService(), new DialogService())
    {
    }

    public MainWindowViewModel(IFileSystemService fileSystem, IDialogService dialogs)
    {
        _fileSystem = fileSystem;
        _dialogs = dialogs;
        ShowStartInfo();
    }

    [ObservableProperty]
    private string _title = "File Lib Comander";

    // Version aus der Assembly (Version in FileLibComander.App.csproj), z. B. "Version 0.2.0"
    public string AppVersion =>
        "Version " + (System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "?");

    // Info-Panel im Fensterbereich: Manuals, ChangeLog oder beim Start "Was ist Neu?" und Schnellstart.
    [ObservableProperty]
    private bool _showInfoPanel;

    public ObservableCollection<InfoSection> InfoSections { get; } = new();

    // Zwischenablage für alle Explorer-Fenster.
    public FileClipboard Clipboard { get; } = new();

    // Beim Start: das Info-Panel zeigt "Was ist Neu?" mit dem neuesten ChangeLog-Eintrag und den Schnellstart.
    private void ShowStartInfo()
    {
        var changelog = LoadResource("ChangeLog.md");
        InfoSections.Clear();
        InfoSections.Add(new InfoSection("Was ist Neu?", ChangeLogParser.LatestEntry(changelog),
            "Ausführlicher Changelog bei Klick auf die Versionsnummer rechts unten !!!"));
        InfoSections.Add(new InfoSection("So wirds gemacht", LoadResource("Schnellstart.md")));
        ShowInfoPanel = true;
    }

    // Button "Manuals" links: die Manuals im Info-Panel anzeigen.
    [RelayCommand]
    private void ShowManual()
    {
        InfoSections.Clear();
        InfoSections.Add(new InfoSection(string.Empty, LoadResource("Manuals.md")));
        ShowInfoPanel = true;
    }

    // Klick auf die Versionsnummer: ChangeLog im Info-Panel anzeigen.
    [RelayCommand]
    private void OpenChangelog()
    {
        InfoSections.Clear();
        InfoSections.Add(new InfoSection(string.Empty, LoadResource("ChangeLog.md")));
        ShowInfoPanel = true;
    }

    [RelayCommand]
    private void CloseInfo() => ShowInfoPanel = false;

    // Button "Optionen" links und Datei > Optionen.
    [RelayCommand]
    private void ShowOptions() => _dialogs.ShowOptions();

    private static string LoadResource(string name)
    {
        using var stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        if (stream is null)
        {
            return $"{name} nicht gefunden.";
        }
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [ObservableProperty]
    private bool _hasWindows;

    [ObservableProperty]
    private int _columnCount = 1;

    public ObservableCollection<OpenWindowItem> OpenWindows { get; } = new();

    // Datei > Neu > Explorer-Fenster: schließt alle Fenster und öffnet genau ein Explorer-Fenster.
    [RelayCommand]
    private void NewWindow(WindowKind kind)
    {
        OpenWindows.Clear();
        AddItem(kind);
    }

    // Neue Library: Explorer links, leere Library rechts, dann Name und Farbe abfragen.
    // Abbrechen entfernt die Library wieder und lässt den Explorer offen.
    [RelayCommand]
    private void NewLibrary()
    {
        OpenWindows.Clear();
        AddItem(WindowKind.Explorer);
        var libraryItem = AddItem(WindowKind.Library);
        var library = (LibraryWindowViewModel)libraryItem.Content;

        var result = _dialogs.AskNameAndColor("Neue Library", "Name der Library festlegen", new HashSet<string>());
        if (result is null)
        {
            OpenWindows.Remove(libraryItem);
            UpdateLayout();
            return;
        }

        library.LibraryName = result.Name;
        library.BackgroundHex = result.ColorHex;
        libraryItem.Title = "Library · " + result.Name;

        // Eine neue Library hat noch keine Kategorie: direkt die Kategorie-Abfrage öffnen.
        library.NewCategory();
    }

    // Datei > Laden: eine gespeicherte Library öffnen (als neues Library-Fenster).
    [RelayCommand]
    private void LoadLibrary()
    {
        var path = _dialogs.AskOpenFile("Library laden", "Library-Dateien (*.json)|*.json");
        if (path is null)
        {
            return;
        }
        if (OpenWindows.Count >= MaxWindows)
        {
            _dialogs.ShowMessage("Maximal 4 Fenster geöffnet.", "Laden");
            return;
        }

        LibraryDocument document;
        try
        {
            document = LibraryFileStore.Load(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            _dialogs.ShowMessage("Laden fehlgeschlagen: " + ex.Message, "Laden");
            return;
        }

        ShowInfoPanel = false;
        var library = LibraryWindowViewModel.FromDocument(document, _dialogs);
        OpenWindows.Add(new OpenWindowItem(WindowKind.Library, library, "Library · " + document.Name));
        UpdateLayout();
    }

    // Button "Library speichern" links: eine offene Library in den Ordner "save" (änderbar) speichern.
    [RelayCommand]
    private void SaveLibrary()
    {
        var libraries = OpenWindowLibraries();
        if (libraries.Count == 0)
        {
            _dialogs.ShowMessage("Keine Library geöffnet. Zuerst eine Library anlegen.", "Library speichern");
            return;
        }

        var library = libraries[0];
        if (libraries.Count > 1)
        {
            var choice = _dialogs.AskChoice(
                "Library speichern",
                "Welche Library soll gespeichert werden?",
                libraries.Select(l => l.LibraryName).ToList());
            if (choice is null)
            {
                return;
            }
            library = libraries[choice.Value];
        }

        SaveLibraries(new[] { library }, "Library speichern");
    }

    // Datei > Deinstallieren: startet den Deinstallierer des Setups und beendet die App.
    // Nur verfügbar, wenn die App mit dem Setup installiert wurde (unins000.exe liegt neben dem Programm).
    [RelayCommand]
    private void Uninstall()
    {
        var uninstaller = Path.Combine(AppContext.BaseDirectory, "unins000.exe");
        if (!File.Exists(uninstaller))
        {
            _dialogs.ShowMessage("Die Deinstallation ist nur in der mit dem Setup installierten Version verfügbar.", "Deinstallieren");
            return;
        }
        if (!_dialogs.Confirm("File Lib Comander wird deinstalliert. Die App wird dazu beendet. Fortfahren?", "Deinstallieren"))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(uninstaller) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            // Zum Beispiel, wenn die Administrator-Abfrage abgebrochen wurde.
            _dialogs.ShowMessage("Deinstallation konnte nicht gestartet werden: " + ex.Message, "Deinstallieren");
            return;
        }
        System.Windows.Application.Current.Shutdown();
    }

    // Datei > Alles speichern: alle offenen Libraries als JSON-Datei (Name der Library) in einen gewählten Ordner.
    [RelayCommand]
    private void SaveAll()
    {
        var libraries = OpenWindowLibraries();
        if (libraries.Count == 0)
        {
            _dialogs.ShowMessage("Keine Library geöffnet. Zuerst eine Library anlegen.", "Alles speichern");
            return;
        }
        SaveLibraries(libraries, "Alles speichern");
    }

    private List<LibraryWindowViewModel> OpenWindowLibraries() =>
        OpenWindows.Select(i => i.Content).OfType<LibraryWindowViewModel>().ToList();

    // Speichert die Libraries in einen Ordner, der standardmäßig "save" neben der App ist. Überschreiben fragt vorher.
    private void SaveLibraries(IReadOnlyList<LibraryWindowViewModel> libraries, string title)
    {
        var folder = _dialogs.AskFolder("Ordner für die Libraries wählen", LibraryFileStore.DefaultFolder);
        if (folder is null)
        {
            return;
        }

        var saved = new List<string>();
        try
        {
            foreach (var library in libraries)
            {
                var document = library.ToDocument();
                var path = LibraryFileStore.PathFor(folder, document.Name);
                if (File.Exists(path) && !_dialogs.Confirm($"\"{Path.GetFileName(path)}\" existiert bereits. Überschreiben?", "Speichern"))
                {
                    continue;
                }
                saved.Add(LibraryFileStore.Save(folder, document));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _dialogs.ShowMessage("Speichern fehlgeschlagen: " + ex.Message, title);
            return;
        }

        _dialogs.ShowMessage($"{saved.Count} Library/Libraries gespeichert in:\n{folder}", title);
    }

    // Ansicht > Fenster hinzufügen: bis zu MaxWindows Fenster insgesamt.
    [RelayCommand(CanExecute = nameof(CanAddWindow))]
    private void AddWindow(WindowKind kind) => AddItem(kind);

    private bool CanAddWindow() => OpenWindows.Count < MaxWindows;

    private OpenWindowItem AddItem(WindowKind kind)
    {
        // Ein neues Fenster soll sichtbar sein: ein offenes Info-Panel wird geschlossen.
        ShowInfoPanel = false;

        var item = kind == WindowKind.Explorer
            ? new OpenWindowItem(kind, new ExplorerWindowViewModel(_fileSystem, Clipboard, _dialogs), "Explorer")
            : new OpenWindowItem(kind, new LibraryWindowViewModel(_dialogs), "Library");

        OpenWindows.Add(item);
        UpdateLayout();
        return item;
    }

    private void UpdateLayout()
    {
        HasWindows = OpenWindows.Count > 0;
        ColumnCount = OpenWindows.Count switch
        {
            <= 1 => 1,
            2 => 2,
            3 => 3,
            _ => 2, // 4 Fenster als 2x2
        };
        AddWindowCommand.NotifyCanExecuteChanged();
    }
}
