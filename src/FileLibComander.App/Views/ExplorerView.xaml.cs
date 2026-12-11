using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FileLibComander.App.ViewModels;

namespace FileLibComander.App.Views;

public partial class ExplorerView : UserControl
{
    public ExplorerView()
    {
        InitializeComponent();
    }

    // Doppelklick auf einen Eintrag: Öffnen-Befehl im ViewModel auslösen.
    // Die Ansicht selbst enthält keine Logik, nur die Weiterleitung der Eingabe.
    private void ListViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: ExplorerRow row } && DataContext is ExplorerWindowViewModel vm)
        {
            vm.OpenEntryCommand.Execute(row);
            e.Handled = true;
        }
    }

    // Klick irgendwo im Explorer macht ihn zum aktiven Explorer (Icons in der Arbeitsleiste).
    private void UserControl_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ExplorerWindowViewModel vm)
        {
            vm.ActivateCommand.Execute(null);
        }
    }
}
