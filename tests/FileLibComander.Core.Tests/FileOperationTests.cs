using FileLibComander.Core.Services;
using Xunit;

namespace FileLibComander.Core.Tests;

public sealed class FileOperationTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "flc-ops-" + Guid.NewGuid().ToString("N"));
    private readonly FileSystemService _service = new();

    public FileOperationTests()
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
    public void CreateFolder_NumbersNameIfItExists()
    {
        var first = _service.CreateFolder(_root, "Neuer Ordner");
        var second = _service.CreateFolder(_root, "Neuer Ordner");

        Assert.True(Directory.Exists(first));
        Assert.True(Directory.Exists(second));
        Assert.EndsWith("Neuer Ordner (2)", second);
    }

    [Fact]
    public void CreateFile_NumbersNameBeforeExtension()
    {
        var first = _service.CreateFile(_root, "Neue Datei.txt");
        var second = _service.CreateFile(_root, "Neue Datei.txt");

        Assert.True(File.Exists(first));
        Assert.EndsWith("Neue Datei (2).txt", second);
    }

    [Fact]
    public void Copy_File_LeavesOriginalAndAddsCopy()
    {
        var source = Path.Combine(_root, "quelle.txt");
        File.WriteAllText(source, "inhalt");
        var target = Path.Combine(_root, "ziel");
        Directory.CreateDirectory(target);

        _service.Copy(source, target);

        Assert.True(File.Exists(source));
        Assert.Equal("inhalt", File.ReadAllText(Path.Combine(target, "quelle.txt")));
    }

    [Fact]
    public void Copy_Folder_CopiesContentsRecursively()
    {
        var source = Path.Combine(_root, "projekt");
        Directory.CreateDirectory(Path.Combine(source, "unter"));
        File.WriteAllText(Path.Combine(source, "unter", "datei.txt"), "x");
        var target = Path.Combine(_root, "ziel");
        Directory.CreateDirectory(target);

        _service.Copy(source, target);

        Assert.True(File.Exists(Path.Combine(target, "projekt", "unter", "datei.txt")));
        Assert.True(Directory.Exists(source));
    }

    [Fact]
    public void Copy_FolderIntoItself_Throws()
    {
        var source = Path.Combine(_root, "projekt");
        var inside = Path.Combine(source, "unter");
        Directory.CreateDirectory(inside);

        Assert.Throws<InvalidOperationException>(() => _service.Copy(source, inside));
    }

    [Fact]
    public void Move_File_RemovesOriginal()
    {
        var source = Path.Combine(_root, "wandert.txt");
        File.WriteAllText(source, "x");
        var target = Path.Combine(_root, "ziel");
        Directory.CreateDirectory(target);

        _service.Move(source, target);

        Assert.False(File.Exists(source));
        Assert.True(File.Exists(Path.Combine(target, "wandert.txt")));
    }

    [Fact]
    public void Move_IntoOwnFolder_DoesNothing()
    {
        var source = Path.Combine(_root, "bleibt.txt");
        File.WriteAllText(source, "x");

        _service.Move(source, _root);

        Assert.True(File.Exists(source));
        Assert.Single(Directory.GetFiles(_root));
    }

    [Fact]
    public void Delete_RemovesFileAndFolder()
    {
        var file = Path.Combine(_root, "weg.txt");
        File.WriteAllText(file, "x");
        var folder = Path.Combine(_root, "weg");
        Directory.CreateDirectory(Path.Combine(folder, "unter"));

        _service.Delete(file);
        _service.Delete(folder);

        Assert.False(File.Exists(file));
        Assert.False(Directory.Exists(folder));
    }
}
