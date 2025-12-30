using Logs.Parsing;
using Logs.Statistics;

namespace Logs.Test;

public class StatsCalculationTests
{
    [Fact(DisplayName = "Расчет статистики на основании локального log-файла")]
    public void HappyPathTest()
    {
        var collector = new StatisticsCollector();

        var entries = new[]
        {
            new NginxLogEntry
            {
                Timestamp = new DateTimeOffset(2025, 1, 10, 10, 0, 0, TimeSpan.Zero),
                Resource = "/index.html",
                StatusCode = 200,
                ResponseSize = 100,
                Protocol = "HTTP/1.1"
            },
            new NginxLogEntry
            {
                Timestamp = new DateTimeOffset(2025, 1, 10, 11, 0, 0, TimeSpan.Zero),
                Resource = "/index.html",
                StatusCode = 200,
                ResponseSize = 300,
                Protocol = "HTTP/1.1"
            },
            new NginxLogEntry
            {
                Timestamp = new DateTimeOffset(2025, 1, 11, 12, 0, 0, TimeSpan.Zero),
                Resource = "/api/data",
                StatusCode = 404,
                ResponseSize = 500,
                Protocol = "HTTP/2.0"
            }
        };

        foreach (var entry in entries)
        {
            collector.Add(entry);
        }

        var sourceFiles = new[] { "access.log" };

        var result = collector.BuildResult(sourceFiles);

        Assert.Equal(3, result.TotalRequestsCount);
        Assert.Equal(sourceFiles, result.Files);

        Assert.Equal(300, result.ResponseSize.Average);
        Assert.Equal(500, result.ResponseSize.Max);
        Assert.Equal(480, result.ResponseSize.P95);

        Assert.Equal(2, result.Resources.Count);
        Assert.Equal("/index.html", result.Resources[0].Resource);
        Assert.Equal(2, result.Resources[0].TotalRequestsCount);
        Assert.Equal("/api/data", result.Resources[1].Resource);
        Assert.Equal(1, result.Resources[1].TotalRequestsCount);

        Assert.Equal(2, result.ResponseCodes.Count);
        Assert.Equal(200, result.ResponseCodes[0].Code);
        Assert.Equal(2, result.ResponseCodes[0].TotalResponsesCount);
        Assert.Equal(404, result.ResponseCodes[1].Code);
        Assert.Equal(1, result.ResponseCodes[1].TotalResponsesCount);

        Assert.Equal(2, result.RequestsPerDate.Count);

        var firstDate = result.RequestsPerDate[0];
        Assert.Equal(new DateOnly(2025, 1, 11), firstDate.Date);
        Assert.Equal(1, firstDate.TotalRequestsCount);
        Assert.Equal(33.33, firstDate.TotalRequestsPercentage);

        var secondDate = result.RequestsPerDate[1];
        Assert.Equal(new DateOnly(2025, 1, 10), secondDate.Date);
        Assert.Equal(2, secondDate.TotalRequestsCount);
        Assert.Equal(66.67, secondDate.TotalRequestsPercentage);

        Assert.Equal(2, result.UniqueProtocols.Count);
        Assert.Contains("HTTP/1.1", result.UniqueProtocols);
        Assert.Contains("HTTP/2.0", result.UniqueProtocols);
    }
}