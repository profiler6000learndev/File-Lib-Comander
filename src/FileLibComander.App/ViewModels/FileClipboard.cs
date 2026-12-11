using CommunityToolkit.Mvvm.ComponentModel;

namespace FileLibComander.App.ViewModels;

// Zwischenablage für Dateien und Ordner. Gilt für alle Explorer-Fenster der App.
// IsCut = true: beim Einfügen wird verschoben, sonst kopiert.
public partial class FileClipboard : ObservableObject
{
    private IReadOnlyList<string> _paths = [];

    [ObservableProperty]
    private bool _hasItems;

    public bool IsCut { get; private set; }

    public IReadOnlyList<string> Paths => _paths;

    public void Set(IReadOnlyList<string> paths, bool isCut)
    {
        _paths = paths.ToList();
        IsCut = isCut;
        HasItems = _paths.Count > 0;
    }

    public void Clear()
    {
        _paths = [];
        IsCut = false;
        HasItems = false;
    }
}
