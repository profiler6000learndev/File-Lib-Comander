using CommunityToolkit.Mvvm.ComponentModel;

namespace FileLibComander.App.Services;

// Anzeigedauer der Tooltips in Sekunden. Die Styles binden daran, Änderungen wirken sofort.
// Der Tooltip erscheint nach 2 Sekunden Hover.
public sealed partial class TooltipSettings : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DurationMs))]
    private int _durationSeconds = 10;

    public int DurationMs => DurationSeconds * 1000;
}
