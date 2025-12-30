using System.Text.Json;
using Logs.Output;
using Logs.Statistics;

namespace Logs.Test;

public class StatsReportTests
{
    private static LogStatistics CreateSampleStats()
    {
        return new LogStatistics
        {
            Files = ["access.log"],
            TotalRequestsCount = 3,
            ResponseSize = new ResponseSizeStatistics { Average = 300, Max = 500, P95 = 500 },
            Resources =
            [
                new ResourceStatistics { Resource = "/index.html", TotalRequestsCount = 2 },
                new ResourceStatistics { Resource = "/api/data", TotalRequestsCount = 1 }
            ],
            ResponseCodes =
            [
                new ResponseCodeStatistics { Code = 200, TotalResponsesCount = 2 },
                new ResponseCodeStatistics { Code = 404, TotalResponsesCount = 1 }
            ],
            RequestsPerDate =
            [
                new RequestsPerDateStatistics { Date = new DateOnly(2025, 1, 10), Weekday = "Friday", TotalRequestsCount = 3, TotalRequestsPercentage = 100 }
            ],
            UniqueProtocols = ["HTTP/1.1"]
        };
    }

    [Fact(DisplayName = "Сохранение статистики в формате JSON")]
    public void JsonTest()
    {
        var stats = CreateSampleStats();
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");

        var writer = new JsonOutputWriter();
        writer.Write(stats, path);

        Assert.True(File.Exists(path));

        var json = File.ReadAllText(path);
        var doc = JsonDocument.Parse(json);

        Assert.True(doc.RootElement.TryGetProperty("totalRequestsCount", out var total));
        Assert.Equal(3, total.GetInt64());
    }

    [Fact(DisplayName = "Сохранение статистики в формате MARKDOWN")]
    public void MarkdownTest()
    {
        var stats = CreateSampleStats();
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".md");

        var writer = new MarkdownOutputWriter();
        writer.Write(stats, path);

        Assert.True(File.Exists(path));

        var text = File.ReadAllText(path);
        Assert.Contains("#### Общая информация", text);
        Assert.Contains("/index.html", text);
    }

    [Fact(DisplayName = "Сохранение статистики в формате ADOC")]
    public void AdocTest()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            OutputWriterFactory.Create("adoc");
        });
    }
}