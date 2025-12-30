namespace Logs.Statistics;

public class RequestsPerDateStatistics
{
    public DateOnly Date { get; init; }
    public string Weekday { get; init; } = "";
    public long TotalRequestsCount { get; init; }
    public double TotalRequestsPercentage { get; init; }
}