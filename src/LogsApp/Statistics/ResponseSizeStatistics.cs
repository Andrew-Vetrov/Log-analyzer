namespace Logs.Statistics;

public class ResponseSizeStatistics
{
    public double Average { get; init; }
    public long Max { get; init; }
    public double P95 { get; init; }
}