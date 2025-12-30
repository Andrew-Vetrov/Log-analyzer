namespace Logs.Statistics;

public class LogStatistics
{
    public IReadOnlyList<string> Files { get; init; } = [];
    public long TotalRequestsCount { get; init; }
    public ResponseSizeStatistics ResponseSize { get; init; } = null!;
    public IReadOnlyList<ResourceStatistics> Resources { get; init; } = [];
    public IReadOnlyList<ResponseCodeStatistics> ResponseCodes { get; init; } = [];
    public IReadOnlyList<RequestsPerDateStatistics> RequestsPerDate { get; init; } = [];
    public IReadOnlyList<string> UniqueProtocols { get; init; } = [];
}