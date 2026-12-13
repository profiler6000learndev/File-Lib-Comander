using FileLibComander.Core.Services;
using Xunit;

namespace FileLibComander.Core.Tests;

public sealed class LibraryColorPaletteTests
{
    [Fact]
    public void Palette_HasTwelveByTwelveDistinctHexColors()
    {
        var colors = LibraryColorPalette.Colors;

        Assert.Equal(144, colors.Count);
        Assert.Equal(144, colors.Distinct().Count());
        Assert.All(colors, c => Assert.Matches("^#[0-9A-F]{6}$", c));
    }

    [Theory]
    [InlineData("#FFFFFF", "#1C2320")]
    [InlineData("#F2F3EF", "#1C2320")]
    [InlineData("#000000", "#FFFFFF")]
    [InlineData("#1F5C5A", "#FFFFFF")]
    public void TextColor_UsesTheHigherContrast(string background, string expected) =>
        Assert.Equal(expected, LibraryColorPalette.TextColorFor(background));

    [Fact]
    public void BlockedAround_CoversColorAndItsNeighbours()
    {
        var colors = LibraryColorPalette.Colors;
        var blocked = LibraryColorPalette.BlockedAround(colors[5 * 12 + 5]);

        // Zeile 4-6, Spalte 4-6: neun Felder
        Assert.Equal(9, blocked.Count);
        Assert.Contains(colors[4 * 12 + 4], blocked);
        Assert.DoesNotContain(colors[7 * 12 + 7], blocked);
    }

    [Fact]
    public void BlockedAround_WrapsTheHueCircle()
    {
        var colors = LibraryColorPalette.Colors;
        var blocked = LibraryColorPalette.BlockedAround(colors[0]);

        // Erste Zeile: Spalte 11 (Farbkreis schließt sich) und Zeile 1 sind Nachbarn
        Assert.Contains(colors[11], blocked);
        Assert.Contains(colors[13], blocked);
        Assert.Equal(6, blocked.Count);
    }

    [Fact]
    public void BlockedAround_UnknownColor_BlocksNothing() =>
        Assert.Empty(LibraryColorPalette.BlockedAround("#F2F3EF"));
}
