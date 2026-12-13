using FileLibComander.Core.Services;
using Xunit;

namespace FileLibComander.Core.Tests;

public sealed class ChangeLogParserTests
{
    [Fact]
    public void LatestEntry_ReturnsFirstSectionOnly()
    {
        const string changelog = "# ChangeLog\n\n## 0.2.2 - 2026-12-13\n\n- neu\n\n## 0.2.1 - 2026-12-12\n\n- alt\n";

        Assert.Equal("## 0.2.2 - 2026-12-13\n\n- neu", ChangeLogParser.LatestEntry(changelog));
    }

    [Fact]
    public void LatestEntry_WithCrLfLineEndings_ReturnsSameText()
    {
        const string changelog = "# ChangeLog\r\n\r\n## 0.2.2\r\n\r\n- neu\r\n\r\n## 0.2.1\r\n- alt\r\n";

        Assert.Equal("## 0.2.2\n\n- neu", ChangeLogParser.LatestEntry(changelog));
    }

    [Fact]
    public void LatestEntry_WithoutEntries_ReturnsEmpty() =>
        Assert.Equal(string.Empty, ChangeLogParser.LatestEntry("# ChangeLog\n"));
}
