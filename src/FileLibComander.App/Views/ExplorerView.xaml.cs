using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FileLibComander.App.ViewModels;

namespace FileLibComander.App.Views;

public partial class ExplorerView : UserControl
{
    // Ort des Mausklicks, um einen Klick von einem Ziehen (Drag and Drop) zu unterscheiden.
    private Point _dragStart;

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

    private void FileList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(null);
    }

    // Markierte Dateien per Drag and Drop herausziehen, z. B. auf eine Kategorie einer Library.
    // Die Dateien werden dabei nicht verschoben oder kopiert, das Ziel entscheidet, was passiert.
    private void FileList_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed || DataContext is not ExplorerWindowViewModel vm)
        {
            return;
        }

        var position = e.GetPosition(null);
        if (Math.Abs(position.X - _dragStart.X) < SystemParameters.MinimumHorizontalDragDistance
            && Math.Abs(position.Y - _dragStart.Y) < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        var paths = vm.SelectedPaths();
        if (paths.Count == 0)
        {
            return;
        }
        DragDrop.DoDragDrop(FileList, new DataObject(DataFormats.FileDrop, paths.ToArray()), DragDropEffects.Copy);
    }
}
