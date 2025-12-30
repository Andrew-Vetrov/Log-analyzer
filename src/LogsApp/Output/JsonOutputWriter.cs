using System.Text.Json;
using Logs.Statistics;

namespace Logs.Output;

public class JsonOutputWriter : IOutputWriter
{
    public void Write(LogStatistics s, string outputPath)
    {
        var jsonObject = new
        {
            files = s.Files,
            totalRequestsCount = s.TotalRequestsCount,
            responseSizeInBytes = new { average = (long)Math.Round(s.ResponseSize.Average), max = s.ResponseSize.Max, p95 = (long)Math.Round(s.ResponseSize.P95) },
            resources = s.Resources.Select(r => new { resource = r.Resource, totalRequestsCount = r.TotalRequestsCount }),
            responseCodes = s.ResponseCodes.Select(c => new { code = c.Code, totalResponsesCount = c.TotalResponsesCount }),
            requestsPerDate = s.RequestsPerDate.Select(d => new { date = d.Date.ToString("yyyy-MM-dd"), weekday = d.Weekday, totalRequestsCount = d.TotalRequestsCount, totalRequestsPercentage = d.TotalRequestsPercentage }),
            uniqueProtocols = s.UniqueProtocols
        };

        var options = new JsonSerializerOptions { WriteIndented = true };

        File.WriteAllText(outputPath, JsonSerializer.Serialize(jsonObject, options));
    }
}