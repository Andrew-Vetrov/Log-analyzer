namespace Logs.Parsing;

public class NginxLogEntry
{
    public string RemoteAddress { get; init; } = "";
    public DateTimeOffset Timestamp { get; init; }
    public string Method { get; init; } = "";
    public string Resource { get; init; } = "";
    public string Protocol { get; init; } = "";
    public int StatusCode { get; init; }
    public long ResponseSize { get; init; }
}