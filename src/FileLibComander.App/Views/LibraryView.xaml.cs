using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FileLibComander.App.ViewModels;

namespace FileLibComander.App.Views;

public partial class LibraryView : UserControl
{
    // Datenformat für Zeilen, die innerhalb der Library gezogen werden.
    private static readonly string LibraryFormat = typeof(LibraryDragData).FullName!;

    // Ort des Mausklicks in einer Tabelle, um einen Klick von einem Ziehen zu unterscheiden.
    private Point _dragStart;

    public LibraryView()
    {
        InitializeComponent();
    }

    // Ziehen über eine Kategorie (Feld oder Block): aus dem Explorer kopieren oder innerhalb der Library verschieben.
    private void Category_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(LibraryFormat))
        {
            e.Effects = DragDropEffects.Move;
        }
        else if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }
        e.Handled = true;
    }

    // Ablegen: Einträge aus dem Explorer werden zugeordnet, Zeilen aus der Library werden verschoben.
    // Auf dem Datenträger passiert in beiden Fällen nichts.
    private void Category_Drop(object sender, DragEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: CategoryItem target } && DataContext is LibraryWindowViewModel vm)
        {
            if (e.Data.GetData(LibraryFormat) is LibraryDragData drag)
            {
                vm.MoveToCategory(drag.Source, target, drag.Paths);
            }
            else if (e.Data.GetData(DataFormats.FileDrop) is string[] paths)
            {
                vm.AddFromExplorer(target, paths);
            }
        }
        e.Handled = true;
    }

    private void Table_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(null);
    }

    // Markierte Zeilen einer Kategorie-Tabelle ziehen, um sie in eine andere Kategorie zu verschieben.
    private void Table_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed
            || sender is not ListView list
            || list.DataContext is not CategoryItem source)
        {
            return;
        }

        var position = e.GetPosition(null);
        if (Math.Abs(position.X - _dragStart.X) < SystemParameters.MinimumHorizontalDragDistance
            && Math.Abs(position.Y - _dragStart.Y) < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        var paths = list.SelectedItems.OfType<LibraryRow>().Select(r => r.FullPath).ToList();
        if (paths.Count == 0)
        {
            return;
        }
        var data = new DataObject(LibraryFormat, new LibraryDragData(source, paths));
        DragDrop.DoDragDrop(list, data, DragDropEffects.Move);
    }
}
