using System.IO;
using System.Windows;
using FileLibComander.App.ViewModels;
using FileLibComander.App.Views;
using Microsoft.Win32;

namespace FileLibComander.App.Services;

// Abfragen an den Nutzer. Als Schnittstelle, damit das ViewModel ohne Fenster auskommt.
public interface IDialogService
{
    bool Confirm(string message, string title);

    // Hinweis mit OK, z. B. nach dem Speichern oder bei einem Fehler.
    void ShowMessage(string message, string title);

    // Name und Farbe (Library oder Kategorie), oder null bei Abbrechen.
    // Gesperrte Farben lassen sich im Raster nicht wählen.
    NameColorResult? AskNameAndColor(string title, string nameLabel, IReadOnlySet<string> blockedColors);

    // Ordner auswählen, startet im Ordner initialFolder (falls vorhanden). Null bei Abbrechen.
    string? AskFolder(string title, string? initialFolder);

    // Datei auswählen, oder null bei Abbrechen.
    string? AskOpenFile(string title, string filter);

    // Auswahl über Schaltflächen: Index der gewählten Option, oder null bei Abbrechen.
    int? AskChoice(string title, string message, IReadOnlyList<string> options);

    // Optionen-Dialog öffnen.
    void ShowOptions();
}

public sealed record NameColorResult(string Name, string ColorHex);

public sealed class DialogService : IDialogService
{
    public bool Confirm(string message, string title) =>
        MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

    public void ShowMessage(string message, string title) =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

    public NameColorResult? AskNameAndColor(string title, string nameLabel, IReadOnlySet<string> blockedColors)
    {
        var dialog = new NameColorDialog(title, nameLabel, blockedColors) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true)
        {
            return null;
        }
        var vm = (NameColorDialogViewModel)dialog.DataContext;
        return new NameColorResult(vm.Name.Trim(), vm.SelectedColor!);
    }

    public string? AskFolder(string title, string? initialFolder)
    {
        var dialog = new OpenFolderDialog { Title = title };
        if (initialFolder is not null && Directory.Exists(initialFolder))
        {
            dialog.InitialDirectory = initialFolder;
        }
        return dialog.ShowDialog() == true ? dialog.FolderName : null;
    }

    public int? AskChoice(string title, string message, IReadOnlyList<string> options)
    {
        var dialog = new ChoiceDialog(title, message, options) { Owner = Application.Current.MainWindow };
        return dialog.ShowDialog() == true ? dialog.Choice : null;
    }

    public string? AskOpenFile(string title, string filter)
    {
        var dialog = new OpenFileDialog { Title = title, Filter = filter };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public void ShowOptions()
    {
        var dialog = new OptionsDialog { Owner = Application.Current.MainWindow };
        dialog.ShowDialog();
    }
}
