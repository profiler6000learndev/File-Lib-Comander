using FileLibComander.Core.Models;
using FileLibComander.Core.Services;
using Xunit;

namespace FileLibComander.Core.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "flc-settings-" + Guid.NewGuid().ToString("N"));

    public SettingsStoreTests() => Directory.CreateDirectory(_folder);

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public void Load_MissingFile_ReturnsDefaults()
    {
        var settings = SettingsStore.Load(Path.Combine(_folder, "fehlt.json"));

        Assert.Equal(10, settings.TooltipDurationSeconds);
    }

    [Fact]
    public void SaveThenLoad_ReturnsSameValue()
    {
        var path = Path.Combine(_folder, "settings.json");

        SettingsStore.Save(path, new AppSettings(25));

        Assert.Equal(25, SettingsStore.Load(path).TooltipDurationSeconds);
    }

    [Fact]
    public void Save_ClampsOutOfRangeValues()
    {
        var path = Path.Combine(_folder, "settings.json");

        SettingsStore.Save(path, new AppSettings(500));

        Assert.Equal(SettingsStore.MaxTooltipSeconds, SettingsStore.Load(path).TooltipDurationSeconds);
    }

    [Fact]
    public void Load_InvalidJson_ReturnsDefaults()
    {
        var path = Path.Combine(_folder, "settings.json");
        File.WriteAllText(path, "{ kaputt");

        Assert.Equal(10, SettingsStore.Load(path).TooltipDurationSeconds);
    }
}
