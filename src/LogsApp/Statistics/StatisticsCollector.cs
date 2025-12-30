using Logs.Parsing;

namespace Logs.Statistics;

public class StatisticsCollector
{
    private readonly Dictionary<int, long> _codes = [];
    private readonly Dictionary<DateOnly, long> _dates = [];
    private readonly HashSet<string> _protocols = [];
    private readonly Dictionary<string, long> _resources = [];
    private readonly List<long> _sizes = [];
    private long _total;

    public void Add(NginxLogEntry entry)
    {
        _total++;
        _sizes.Add(entry.ResponseSize);
        _protocols.Add(entry.Protocol);

        _resources[entry.Resource] = _resources.GetValueOrDefault(entry.Resource) + 1;
        _codes[entry.StatusCode] = _codes.GetValueOrDefault(entry.StatusCode) + 1;

        var date = DateOnly.FromDateTime(entry.Timestamp.DateTime);
        _dates[date] = _dates.GetValueOrDefault(date) + 1;
    }

    public LogStatistics BuildResult(IReadOnlyList<string> sourceNames)
    {
        _sizes.Sort();
        const double p = 0.95;
        long p95;
        if (_sizes.Count == 0)
        {
            p95 = 0;
        }
        else
        {
            var idx = (_sizes.Count - 1) * p;
            var lower = (int)Math.Floor(idx);
            var upper = (int)Math.Ceiling(idx);
            if (lower == upper)
            {
                p95 = _sizes[lower];
            }
            else
            {
                p95 = (long)Math.Round(_sizes[lower] + (idx - lower) * (_sizes[upper] - _sizes[lower]));
            }
        }


        return new LogStatistics
        {
            Files = sourceNames,
            TotalRequestsCount = _total,
            ResponseSize = new ResponseSizeStatistics { Average = Math.Round(_sizes.DefaultIfEmpty().Average(), 2), Max = _sizes.DefaultIfEmpty().Max(), P95 = p95 },
            Resources = _resources
                .OrderByDescending(x => x.Value)
                .Take(10)
                .Select(x => new ResourceStatistics { Resource = x.Key, TotalRequestsCount = x.Value })
                .ToList(),
            ResponseCodes = _codes
                .OrderByDescending(x => x.Value)
                .Select(x => new ResponseCodeStatistics { Code = x.Key, TotalResponsesCount = x.Value })
                .ToList(),
            RequestsPerDate = _dates
                .OrderBy(x => x.Value)
                .Select(x => new RequestsPerDateStatistics { Date = x.Key, Weekday = x.Key.DayOfWeek.ToString(), TotalRequestsCount = x.Value, TotalRequestsPercentage = Math.Round((double)x.Value / _total * 100, 2) })
                .ToList(),
            UniqueProtocols = _protocols.ToList()
        };
    }
}