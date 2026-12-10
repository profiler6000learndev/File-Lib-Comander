using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FileLibComander.App.ViewModels;

public enum WindowKind
{
    Explorer,
    Library
}

public sealed class OpenWindowItem
{
    public OpenWindowItem(WindowKind kind)
    {
        Kind = kind;
    }

    public WindowKind Kind { get; }

    public string Title => Kind == WindowKind.Explorer ? "Explorer" : "Library";
}

public partial class MainWindowViewModel : ObservableObject
{
    public const int MaxWindows = 4;

    [ObservableProperty]
    private string _title = "File Lib Comander";

    // Version aus der Assembly (Version in FileLibComander.App.csproj), z. B. "Version 0.2.0"
    public string AppVersion =>
        "Version " + (System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "?");

    [ObservableProperty]
    private bool _showChangelog;

    [ObservableProperty]
    private string _changelogText = string.Empty;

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
        OpenWindows.Add(new OpenWindowItem(kind));
        UpdateLayout();
    }

    // Ansicht > Fenster hinzufügen: bis zu MaxWindows Fenster insgesamt.
    [RelayCommand(CanExecute = nameof(CanAddWindow))]
    private void AddWindow(WindowKind kind)
    {
        OpenWindows.Add(new OpenWindowItem(kind));
        UpdateLayout();
    }

    private bool CanAddWindow() => OpenWindows.Count < MaxWindows;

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
