using System.Windows;
using FileLibComander.App.ViewModels;

namespace FileLibComander.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
