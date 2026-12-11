using FileLibComander.Core.Models;

namespace FileLibComander.Core.Services;

public sealed class FileSystemService : IFileSystemService
{
    public IReadOnlyList<FileSystemEntry> GetDrives()
    {
        var drives = new List<FileSystemEntry>();
        foreach (var drive in DriveInfo.GetDrives())
        {
            if (!drive.IsReady)
            {
                continue;
            }

            var letter = drive.Name.TrimEnd('\\');
            var label = string.IsNullOrWhiteSpace(drive.VolumeLabel) ? "Lokaler Datenträger" : drive.VolumeLabel;
            drives.Add(new FileSystemEntry(
                Name: $"{label} ({letter})",
                FullPath: drive.RootDirectory.FullName,
                Kind: FileSystemEntryKind.Drive,
                Modified: null,
                Size: drive.TotalSize,
                FreeSpace: drive.AvailableFreeSpace));
        }
        return drives;
    }

    public DirectoryListing GetEntries(string path)
    {
        try
        {
            var directory = new DirectoryInfo(path);
            if (!directory.Exists)
            {
                return new DirectoryListing([], $"Der Ordner existiert nicht: {path}");
            }

            // Versteckte und Systemeinträge werden nicht angezeigt (Standard der EnumerationOptions).
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = false,
                IgnoreInaccessible = false,
            };

            var entries = directory.EnumerateFileSystemInfos("*", options)
                .Select(ToEntry)
                .OrderBy(e => e.Kind == FileSystemEntryKind.Folder ? 0 : 1)
                .ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            return new DirectoryListing(entries, null);
        }
        catch (UnauthorizedAccessException)
        {
            return new DirectoryListing([], "Zugriff auf diesen Ordner wurde verweigert.");
        }
        catch (IOException ex)
        {
            return new DirectoryListing([], $"Der Ordner konnte nicht gelesen werden: {ex.Message}");
        }
    }

    public string? GetParent(string path)
    {
        var root = Path.GetPathRoot(path);
        if (root is not null && string.Equals(Path.TrimEndingDirectorySeparator(path), Path.TrimEndingDirectorySeparator(root), StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        return Directory.GetParent(path)?.FullName;
    }

    public string CreateFolder(string parentPath, string name)
    {
        var target = UniquePath(parentPath, name, isFolder: true);
        Directory.CreateDirectory(target);
        return target;
    }

    public string CreateFile(string parentPath, string name)
    {
        var target = UniquePath(parentPath, name, isFolder: false);
        File.Create(target).Dispose();
        return target;
    }

    public void Copy(string sourcePath, string targetDirectory)
    {
        var name = Path.GetFileName(TrimEnd(sourcePath));
        if (Directory.Exists(sourcePath))
        {
            EnsureNotInside(sourcePath, targetDirectory);
            CopyDirectory(sourcePath, UniquePath(targetDirectory, name, isFolder: true));
        }
        else
        {
            File.Copy(sourcePath, UniquePath(targetDirectory, name, isFolder: false));
        }
    }

    public void Move(string sourcePath, string targetDirectory)
    {
        var name = Path.GetFileName(TrimEnd(sourcePath));
        // Verschieben in den eigenen Ordner ist ein Nichts-Tun.
        if (string.Equals(Path.GetDirectoryName(Path.GetFullPath(sourcePath)), Path.GetFullPath(targetDirectory), StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (Directory.Exists(sourcePath))
        {
            EnsureNotInside(sourcePath, targetDirectory);
            Directory.Move(sourcePath, UniquePath(targetDirectory, name, isFolder: true));
        }
        else
        {
            File.Move(sourcePath, UniquePath(targetDirectory, name, isFolder: false));
        }
    }

    public void Delete(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
        else
        {
            File.Delete(path);
        }
    }

    private static FileSystemEntry ToEntry(FileSystemInfo info) =>
        info switch
        {
            DirectoryInfo dir => new FileSystemEntry(dir.Name, dir.FullName, FileSystemEntryKind.Folder, dir.LastWriteTime, null, null, dir.CreationTime, dir.Attributes),
            FileInfo file => new FileSystemEntry(file.Name, file.FullName, FileSystemEntryKind.File, file.LastWriteTime, file.Length, null, file.CreationTime, file.Attributes),
            _ => new FileSystemEntry(info.Name, info.FullName, FileSystemEntryKind.File, info.LastWriteTime, null, null, info.CreationTime, info.Attributes),
        };

    // Freier Pfad im Zielordner: "Name", "Name (2)", "Name (3)" ... bzw. bei Dateien "Name (2).ext".
    private static string UniquePath(string directory, string name, bool isFolder)
    {
        var candidate = Path.Combine(directory, name);
        if (!Exists(candidate))
        {
            return candidate;
        }

        var stem = isFolder ? name : Path.GetFileNameWithoutExtension(name);
        var extension = isFolder ? string.Empty : Path.GetExtension(name);
        for (var i = 2; ; i++)
        {
            candidate = Path.Combine(directory, $"{stem} ({i}){extension}");
            if (!Exists(candidate))
            {
                return candidate;
            }
        }
    }

    private static bool Exists(string path) => File.Exists(path) || Directory.Exists(path);

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source))
        {
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
        }
        foreach (var dir in Directory.GetDirectories(source))
        {
            CopyDirectory(dir, Path.Combine(target, Path.GetFileName(dir)));
        }
    }

    // Ein Ordner darf nicht in sich selbst (oder einen Unterordner davon) kopiert bzw. verschoben werden.
    private static void EnsureNotInside(string sourceDirectory, string targetDirectory)
    {
        var source = Path.TrimEndingDirectorySeparator(Path.GetFullPath(sourceDirectory)) + Path.DirectorySeparatorChar;
        var target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(targetDirectory)) + Path.DirectorySeparatorChar;
        if (target.StartsWith(source, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Ein Ordner kann nicht in sich selbst kopiert oder verschoben werden.");
        }
    }

    private static string TrimEnd(string path) => Path.TrimEndingDirectorySeparator(path);
}
