using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileLibComander.App.Services;
using FileLibComander.Core.Services;

namespace FileLibComander.App.ViewModels;

// Ein Feld des Farbrasters. IsBlocked: nicht wählbar, wird mit einem Kreuz markiert.
public sealed record ColorSwatch(string Hex, SolidColorBrush Brush, SolidColorBrush CrossBrush, bool IsBlocked);

// Dialog für Name und Farbe, genutzt für neue Libraries und Kategorien.
public partial class NameColorDialogViewModel : ObservableObject
{
    private readonly IReadOnlySet<string> _blockedColors;

    public NameColorDialogViewModel(string nameLabel, IReadOnlySet<string> blockedColors)
    {
        NameLabel = nameLabel;
        _blockedColors = blockedColors;
        Swatches = LibraryColorPalette.Colors
            .Select(hex => new ColorSwatch(
                hex,
                HexBrush.From(hex),
                HexBrush.From(LibraryColorPalette.TextColorFor(hex)),
                blockedColors.Contains(hex)))
            .ToList();
    }

    public string NameLabel { get; }

    public IReadOnlyList<ColorSwatch> Swatches { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanConfirm))]
    private string _name = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanConfirm), nameof(PreviewBrush), nameof(PreviewTextBrush))]
    private string? _selectedColor;

    // OK ist erst möglich, wenn ein Name und eine wählbare Farbe gewählt sind.
    public bool CanConfirm => !string.IsNullOrWhiteSpace(Name) && SelectedColor is not null;

    public SolidColorBrush? PreviewBrush => SelectedColor is null ? null : HexBrush.From(SelectedColor);

    public SolidColorBrush PreviewTextBrush =>
        HexBrush.From(LibraryColorPalette.TextColorFor(SelectedColor ?? LibraryColorPalette.WhiteHex));

    [RelayCommand(CanExecute = nameof(CanSelectColor))]
    private void SelectColor(string? hex) => SelectedColor = hex;

    private bool CanSelectColor(string? hex) => hex is not null && !_blockedColors.Contains(hex);
}
