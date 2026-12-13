using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FileLibComander.App.Views;

// Auswahl-Dialog mit beliebig vielen Schaltflächen. Choice ist der Index der gewählten Option, null bei Abbrechen.
public sealed class ChoiceDialog : Window
{
    public ChoiceDialog(string title, string message, IReadOnlyList<string> options)
    {
        Title = title;
        ResizeMode = ResizeMode.NoResize;
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        Background = (Brush)FindResource("Base.Stein");

        var panel = new StackPanel { Margin = new Thickness(16), MaxWidth = 420 };
        panel.Children.Add(new TextBlock
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 16),
            Foreground = (Brush)FindResource("Ink.Tinte"),
        });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        for (var i = 0; i < options.Count; i++)
        {
            var index = i;
            var button = new Button
            {
                Content = options[i],
                Padding = new Thickness(12, 4, 12, 4),
                Margin = new Thickness(0, 0, 6, 0),
                IsDefault = i == 0,
            };
            button.Click += (_, _) =>
            {
                Choice = index;
                DialogResult = true;
            };
            buttons.Children.Add(button);
        }
        buttons.Children.Add(new Button { Content = "Abbrechen", Padding = new Thickness(12, 4, 12, 4), IsCancel = true });

        panel.Children.Add(buttons);
        Content = panel;
    }

    public int? Choice { get; private set; }
}
