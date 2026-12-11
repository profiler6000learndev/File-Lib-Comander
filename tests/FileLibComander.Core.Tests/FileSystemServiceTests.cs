using FileLibComander.Core.Models;
using FileLibComander.Core.Services;
using Xunit;

namespace FileLibComander.Core.Tests;

public sealed class FileSystemServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "flc-tests-" + Guid.NewGuid().ToString("N"));
    private readonly FileSystemService _service = new();

    public FileSystemServiceTests()
    {
        Directory.CreateDirectory(_root);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public void GetEntries_ListsFoldersFirst_ThenFiles_AlphabeticallyWithinEachGroup()
    {
        Directory.CreateDirectory(Path.Combine(_root, "beta"));
        Directory.CreateDirectory(Path.Combine(_root, "Alpha"));
        File.WriteAllText(Path.Combine(_root, "zeta.txt"), "z");
        File.WriteAllText(Path.Combine(_root, "apfel.txt"), "a");

        var listing = _service.GetEntries(_root);

        Assert.Null(listing.Error);
        Assert.Equal(
            new[] { "Alpha", "beta", "apfel.txt", "zeta.txt" },
            listing.Entries.Select(e => e.Name).ToArray());
        Assert.Equal(FileSystemEntryKind.Folder, listing.Entries[0].Kind);
        Assert.Equal(FileSystemEntryKind.File, listing.Entries[2].Kind);
    }

    [Fact]
    public void GetEntries_FileSizeIsReported()
    {
        File.WriteAllText(Path.Combine(_root, "daten.bin"), new string('x', 42));

        var entry = Assert.Single(_service.GetEntries(_root).Entries);

        Assert.Equal(42, entry.Size);
        Assert.NotNull(entry.Modified);
    }

    [Fact]
    public void GetEntries_MissingFolder_ReturnsErrorInsteadOfThrowing()
    {
        var missing = Path.Combine(_root, "gibt-es-nicht");

        var listing = _service.GetEntries(missing);

        Assert.Empty(listing.Entries);
        Assert.NotNull(listing.Error);
    }

    [Fact]
    public void GetParent_OfSubfolder_ReturnsParentFolder()
    {
        var child = Path.Combine(_root, "kind");
        Directory.CreateDirectory(child);

        Assert.Equal(Path.GetFullPath(_root).TrimEnd('\\'), _service.GetParent(child)!.TrimEnd('\\'));
    }

    [Fact]
    public void GetParent_OfDriveRoot_ReturnsNull()
    {
        var root = Path.GetPathRoot(Path.GetFullPath(_root))!;

        Assert.Null(_service.GetParent(root));
    }

    [Fact]
    public void GetDrives_ReturnsOnlyDriveEntries()
    {
        var drives = _service.GetDrives();

        Assert.NotEmpty(drives);
        Assert.All(drives, d => Assert.Equal(FileSystemEntryKind.Drive, d.Kind));
    }

    [Theory]
    [InlineData(0, "0 B")]
    [InlineData(1023, "1023 B")]
    [InlineData(1536, "1,5 KB")]
    public void SizeFormatter_FormatsSmallSizes(long bytes, string expected)
    {
        // Dezimaltrennzeichen hängt von der Kultur ab; Ausgabe mit aktueller Kultur vergleichen.
        Assert.Equal(expected.Replace(",", System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator),
                     SizeFormatter.Format(bytes));
    }
}
