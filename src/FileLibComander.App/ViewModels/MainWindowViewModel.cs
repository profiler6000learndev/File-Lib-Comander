using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileLibComander.App.Services;
using FileLibComander.Core.Services;

namespace FileLibComander.App.ViewModels;

public enum WindowKind
{
    Explorer,
    Library
}

public sealed class OpenWindowItem
{
    public OpenWindowItem(WindowKind kind, IFileSystemService fileSystem, FileClipboard clipboard, IDialogService dialogs)
    {
        Kind = kind;
        // Explorer zeigt das Dateisystem; Library ist noch ein Platzhalter.
        Content = kind == WindowKind.Explorer
            ? new ExplorerWindowViewModel(fileSystem, clipboard, dialogs)
            : "Inhalt folgt";
    }

    public WindowKind Kind { get; }

    public string Title => Kind == WindowKind.Explorer ? "Explorer" : "Library";

    // Inhalt des Fensters: ExplorerWindowViewModel oder Text-Platzhalter.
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
    }

    [ObservableProperty]
    private string _title = "File Lib Comander";

    // Version aus der Assembly (Version in FileLibComander.App.csproj), z. B. "Version 0.2.0"
    public string AppVersion =>
        "Version " + (System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "?");

    [ObservableProperty]
    private bool _showChangelog;

    [ObservableProperty]
    private string _changelogText = string.Empty;

    // Zwischenablage für alle Explorer-Fenster.
    public FileClipboard Clipboard { get; } = new();

    // Der Explorer, dessen Icons in der Arbeitsleiste gelten (der zuletzt angeklickte).
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasActiveExplorer))]
    private ExplorerWindowViewModel? _activeExplorer;

    // Solange ein Explorer aktiv ist, zeigt die Arbeitsleiste die Icons statt des Titels.
    public bool HasActiveExplorer => ActiveExplorer is not null;

    // Klick auf die Versionsnummer: ChangeLog im Panel rechts anzeigen.
    [RelayCommand]
    private void OpenChangelog()
    {
        ChangelogText = LoadChangelog();
        ShowChangelog = true;
    }

    [RelayCommand]
    private void CloseChangelog() => ShowChangelog = false;

    private static string LoadChangelog()
    {
        using var stream = System.Reflection.Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("ChangeLog.md");
        if (stream is null)
        {
            return "ChangeLog nicht gefunden.";
        }
        using var reader = new System.IO.StreamReader(stream);
        return reader.ReadToEnd();
    }

    [ObservableProperty]
    private bool _hasWindows;

    [ObservableProperty]
    private int _columnCount = 1;

    public ObservableCollection<OpenWindowItem> OpenWindows { get; } = new();

    // Datei > Neu: schließt alle Fenster und öffnet genau ein Fenster des gewählten Typs.
    [RelayCommand]
    private void NewWindow(WindowKind kind)
    {
        OpenWindows.Clear();
        ActiveExplorer = null;
        AddItem(kind);
    }

    // Ansicht > Fenster hinzufügen: bis zu MaxWindows Fenster insgesamt.
    [RelayCommand(CanExecute = nameof(CanAddWindow))]
    private void AddWindow(WindowKind kind) => AddItem(kind);

    private bool CanAddWindow() => OpenWindows.Count < MaxWindows;

    private void AddItem(WindowKind kind)
    {
        // Ein neues Fenster soll sichtbar sein: ein offenes ChangeLog-Overlay wird geschlossen.
        ShowChangelog = false;

        var item = new OpenWindowItem(kind, _fileSystem, Clipboard, _dialogs);
        OpenWindows.Add(item);
        if (item.Content is ExplorerWindowViewModel explorer)
        {
            explorer.Activated += (_, _) => ActiveExplorer = explorer;
            ActiveExplorer = explorer;
        }
        UpdateLayout();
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
