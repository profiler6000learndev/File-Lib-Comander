using System.Windows;
using System.Windows.Input;
using FileLibComander.App.ViewModels;

namespace FileLibComander.App.Views;

public partial class NameColorDialog : Window
{
    public NameColorDialog(string title, string nameLabel, IReadOnlySet<string> blockedColors)
    {
        InitializeComponent();
        DataContext = new NameColorDialogViewModel(nameLabel, blockedColors);
        Title = title;

        // Der Cursor steht sofort im Namensfeld, sobald der Dialog erscheint.
        Loaded += (_, _) =>
        {
            NameBox.Focus();
            Keyboard.Focus(NameBox);
        };
    }

    // OK ist nur aktiv, wenn Name und Farbe gewählt sind (CanConfirm).
    private void Ok_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
