using FileLibComander.Core.Models;
using FileLibComander.Core.Services;
using Xunit;

namespace FileLibComander.Core.Tests;

public sealed class LibraryFileStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "flc-library-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public void Save_WritesFileNamedAfterLibrary_AndLoadReturnsSameContent()
    {
        var document = new LibraryDocument(
            "Privat",
            "#1F5C5A",
            [new LibraryCategory("Rechnungen", "#C2EDC6", ["C:/Ablage/rechnung.pdf"])]);

        var path = LibraryFileStore.Save(_folder, document);

        Assert.Equal(Path.Combine(_folder, "Privat.json"), path);
        var loaded = LibraryFileStore.Load(path);
        Assert.Equal(document.Name, loaded.Name);
        Assert.Equal(document.ColorHex, loaded.ColorHex);
        var category = Assert.Single(loaded.Categories);
        Assert.Equal("Rechnungen", category.Name);
        Assert.Equal("#C2EDC6", category.ColorHex);
        Assert.Equal(new[] { "C:/Ablage/rechnung.pdf" }, category.FilePaths);
    }

    [Fact]
    public void PathFor_ReplacesInvalidFileNameCharacters()
    {
        var path = LibraryFileStore.PathFor(_folder, "Ar/chiv: 2026");

        Assert.Equal(Path.Combine(_folder, "Ar_chiv_ 2026.json"), path);
    }

    [Fact]
    public void PathFor_EmptyName_UsesFallback()
    {
        Assert.Equal(Path.Combine(_folder, "Library.json"), LibraryFileStore.PathFor(_folder, "   "));
    }
}
