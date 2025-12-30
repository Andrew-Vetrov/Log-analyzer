using System.Globalization;
using Logs.Filtering;
using Logs.Input;
using Logs.Parsing;

namespace Logs.Test;

public class LogFileParsingTests
{
    private static readonly string ValidLogLine =
        "127.0.0.1 - - [10/Oct/2000:13:55:36 +0000] \"GET /index.html HTTP/1.1\" 200 2326";

    private static readonly string InvalidLogLine =
        "THIS IS NOT A VALID LOG LINE";

    [Fact(DisplayName = "На вход передан валидный локальный log-файл")]
    public void LocalFileProcessingTest()
    {
        var tempFile = Path.GetTempFileName();
        File.WriteAllLines(tempFile, [ValidLogLine]);

        var source = new LocalFileLogSource(tempFile);
        var lines = source.ReadLines().ToList();

        Assert.Single(lines);
        Assert.Equal(ValidLogLine, lines[0]);

        File.Delete(tempFile);
    }

    [Fact(DisplayName = "На вход передан валидный удаленный log-файл")]
    public void RemoteFileProcessingTest()
    {
        const string fakeUrl = "https://example.com/log.txt";

        var source = new RemoteLogSource(fakeUrl);

        Assert.Equal(fakeUrl, source.SourceName);
    }

    [Fact(DisplayName = "На вход передан валидный локальный log-файл, часть строк в котором нужно отфильтровать по --from и --to")]
    public void LocalFileProcessingAndFilteringTest()
    {
        var entryInsideRange = new NginxLogEntry
        {
            Timestamp = DateTimeOffset.Parse(
                "2025-01-10T12:00:00+00:00",
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind)
        };

        var entryBeforeRange = new NginxLogEntry
        {
            Timestamp = DateTimeOffset.Parse(
                "2025-01-01T00:00:00+00:00",
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind)
        };

        var from = DateTimeOffset.Parse("2025-01-05T00:00:00+00:00");
        var to = DateTimeOffset.Parse("2025-01-20T00:00:00+00:00");

        var filter = new DateRangeFilter(from, to);

        Assert.True(filter.IsMatch(entryInsideRange));
        Assert.False(filter.IsMatch(entryBeforeRange));
    }

    [Fact(DisplayName = "На вход передан локальный log-файл, часть строк в котором не подходит под формат")]
    public void DamagedLocalFileProcessingTest()
    {
        var tempFile = Path.GetTempFileName();
        File.WriteAllLines(tempFile, [
            ValidLogLine,
            InvalidLogLine,
            ValidLogLine
        ]);

        var source = new LocalFileLogSource(tempFile);
        var lines = source.ReadLines().ToList();

        Assert.Equal(3, lines.Count);
        Assert.Contains(InvalidLogLine, lines);

        File.Delete(tempFile);
    }
}