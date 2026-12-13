using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileLibComander.App.Services;
using FileLibComander.Core.Models;
using FileLibComander.Core.Services;

namespace FileLibComander.App.ViewModels;

// Eine Zeile der Dateiliste mit Anzeigetexten für die Spalten.
public partial class ExplorerRow : ObservableObject
{
    public ExplorerRow(FileSystemEntry entry)
    {
        Entry = entry;
    }

    public FileSystemEntry Entry { get; }

    [ObservableProperty]
    private bool _isSelected;

    public string Name => Entry.Name;

    public string Size => Entry.Kind switch
    {
        FileSystemEntryKind.Drive => $"{SizeFormatter.Format(Entry.FreeSpace ?? 0)} frei von {SizeFormatter.Format(Entry.Size ?? 0)}",
        FileSystemEntryKind.File => SizeFormatter.Format(Entry.Size ?? 0),
        _ => string.Empty,
    };

    public string Created => Entry.Created?.ToString("g", CultureInfo.CurrentCulture) ?? string.Empty;

    public string Modified => Entry.Modified?.ToString("g", CultureInfo.CurrentCulture) ?? string.Empty;

    public string Type => Entry.Kind switch
    {
        FileSystemEntryKind.Drive => "Laufwerk",
        FileSystemEntryKind.Folder => "Ordner",
        _ => FileTypeName(Entry.Name),
    };

    public string Rights => Entry.Attributes is { } attributes
        ? (attributes.HasFlag(FileAttributes.ReadOnly) ? "Nur lesen" : "Lesen und schreiben")
        : string.Empty;

    private static string FileTypeName(string name)
    {
        var extension = Path.GetExtension(name);
        return extension.Length == 0 ? "Datei" : $"{extension.TrimStart('.').ToUpperInvariant()}-Datei";
    }
}

public partial class ExplorerWindowViewModel : ObservableObject
{
    private readonly IFileSystemService _fileSystem;
    private readonly FileClipboard _clipboard;
    private readonly IDialogService _dialogs;

    // null = Startansicht "Arbeitsplatz" (Laufwerke), sonst der aktuelle Ordner.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PathText))]
    [NotifyCanExecuteChangedFor(nameof(GoUpCommand))]
    private string? _currentPath;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    public ExplorerWindowViewModel(IFileSystemService fileSystem, FileClipboard clipboard, IDialogService dialogs)
    {
        _fileSystem = fileSystem;
        _clipboard = clipboard;
        _dialogs = dialogs;
        Load();
    }

    public ObservableCollection<ExplorerRow> Entries { get; } = new();

    public string PathText => CurrentPath ?? "Arbeitsplatz";

    // Zwischenablage für Einfügen-Icon (wird mit der Auswahl gefüllt).
    public FileClipboard Clipboard => _clipboard;

    public bool HasError => ErrorMessage is not null;

    // Doppelklick: Laufwerk oder Ordner öffnen. Dateien öffnen folgt in einem eigenen Issue.
    [RelayCommand]
    private void OpenEntry(ExplorerRow? row)
    {
        if (row is null || row.Entry.Kind == FileSystemEntryKind.File)
        {
            return;
        }
        Navigate(row.Entry.FullPath);
    }

    // Enter: den ersten markierten Ordner bzw. das Laufwerk öffnen.
    [RelayCommand]
    private void OpenSelected() => OpenEntry(SelectedRows().FirstOrDefault());

    [RelayCommand(CanExecute = nameof(CanGoUp))]
    private void GoUp()
    {
        var parent = _fileSystem.GetParent(CurrentPath!);
        if (parent is null)
        {
            GoToComputer();
            return;
        }
        Navigate(parent);
    }

    private bool CanGoUp() => CurrentPath is not null;

    [RelayCommand]
    private void GoToComputer()
    {
        CurrentPath = null;
        Load();
    }

    [RelayCommand]
    private void Refresh() => Load();

    [RelayCommand]
    private void NewFolder()
    {
        if (CurrentPath is null)
        {
            ShowNoTargetFolder();
            return;
        }
        RunFileOperation(() => _fileSystem.CreateFolder(CurrentPath, "Neuer Ordner"));
    }

    [RelayCommand]
    private void NewFile()
    {
        if (CurrentPath is null)
        {
            ShowNoTargetFolder();
            return;
        }
        RunFileOperation(() => _fileSystem.CreateFile(CurrentPath, "Neue Datei.txt"));
    }

    [RelayCommand]
    private void Copy() => PutInClipboard(isCut: false);

    [RelayCommand]
    private void Cut() => PutInClipboard(isCut: true);

    // Fügt die Zwischenablage im aktuellen Ordner ein: kopiert oder verschiebt.
    [RelayCommand]
    private void Paste()
    {
        if (CurrentPath is null)
        {
            ShowNoTargetFolder();
            return;
        }
        if (!_clipboard.HasItems)
        {
            return;
        }

        var isCut = _clipboard.IsCut;
        var paths = _clipboard.Paths.ToList();
        RunFileOperation(() =>
        {
            foreach (var path in paths)
            {
                if (isCut)
                {
                    _fileSystem.Move(path, CurrentPath);
                }
                else
                {
                    _fileSystem.Copy(path, CurrentPath);
                }
            }
            if (isCut)
            {
                _clipboard.Clear();
            }
        });
    }

    [RelayCommand]
    private void SelectAll()
    {
        foreach (var row in Entries)
        {
            row.IsSelected = true;
        }
    }

    [RelayCommand]
    private void Delete()
    {
        var paths = SelectedRows()
            .Where(r => r.Entry.Kind != FileSystemEntryKind.Drive)
            .Select(r => r.Entry.FullPath)
            .ToList();
        if (paths.Count == 0)
        {
            return;
        }
        if (!_dialogs.Confirm($"{paths.Count} Element(e) endgültig löschen?", "Löschen"))
        {
            return;
        }
        RunFileOperation(() =>
        {
            foreach (var path in paths)
            {
                _fileSystem.Delete(path);
            }
        });
    }

    private void PutInClipboard(bool isCut)
    {
        var paths = SelectedRows()
            .Where(r => r.Entry.Kind != FileSystemEntryKind.Drive)
            .Select(r => r.Entry.FullPath)
            .ToList();
        if (paths.Count == 0)
        {
            return;
        }
        _clipboard.Set(paths, isCut);
    }

    private List<ExplorerRow> SelectedRows() => Entries.Where(r => r.IsSelected).ToList();

    // Pfade der markierten Dateien und Ordner (ohne Laufwerke) für Drag and Drop.
    public IReadOnlyList<string> SelectedPaths() =>
        SelectedRows().Where(r => r.Entry.Kind != FileSystemEntryKind.Drive).Select(r => r.Entry.FullPath).ToList();

    private void ShowNoTargetFolder() =>
        ErrorMessage = "Hier kann nichts angelegt oder eingefügt werden. Bitte zuerst einen Ordner öffnen.";

    // Führt eine Dateioperation aus und lädt danach den Ordner neu. Fehler werden angezeigt, nicht geworfen.
    private void RunFileOperation(Action operation)
    {
        string? error = null;
        try
        {
            operation();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            error = ex.Message;
        }
        Load();
        if (error is not null)
        {
            ErrorMessage = error;
        }
    }

    private void Navigate(string path)
    {
        CurrentPath = path;
        Load();
    }

    private void Load()
    {
        Entries.Clear();

        if (CurrentPath is null)
        {
            ErrorMessage = null;
            foreach (var drive in _fileSystem.GetDrives())
            {
                Entries.Add(new ExplorerRow(drive));
            }
            return;
        }

        var listing = _fileSystem.GetEntries(CurrentPath);
        ErrorMessage = listing.Error;
        foreach (var entry in listing.Entries)
        {
            Entries.Add(new ExplorerRow(entry));
        }
    }
}
