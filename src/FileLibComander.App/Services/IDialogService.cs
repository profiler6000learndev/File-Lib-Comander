using System.Windows;

namespace FileLibComander.App.Services;

// Abfragen an den Nutzer. Als Schnittstelle, damit das ViewModel ohne Fenster auskommt.
public interface IDialogService
{
    bool Confirm(string message, string title);
}

public sealed class DialogService : IDialogService
{
    public bool Confirm(string message, string title) =>
        MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
}
