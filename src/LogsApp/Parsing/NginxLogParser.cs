using System.Globalization;
using System.Text.RegularExpressions;

namespace Logs.Parsing;

public static class NginxLogParser
{
    private static readonly Regex Regex = new(
        @"^(?<ip>\S+) - (?<user>\S+) \[(?<datetime>[^\]]+)\] ""(?<method>\S+) (?<resource>\S+)(?: (?<protocol>\S+))?"" (?<status>\d{3}) (?<bytes>\d+) ""(?<referer>[^""]*)"" ""(?<agent>[^""]*)""$",
        RegexOptions.Compiled);

    public static bool TryParse(string line, out NginxLogEntry entry)
    {
        entry = null!;

        var match = Regex.Match(line);
        if (!match.Success)
        {
            return false;
        }

        if (!DateTimeOffset.TryParseExact(
                match.Groups["datetime"].Value,
                "d/MMM/yyyy:HH:mm:ss zzz",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var timestamp))
        {
            return false;
        }

        var protocolGroup = match.Groups["protocol"];
        var protocol = protocolGroup.Success
            ? protocolGroup.Value
            : string.Empty;

        entry = new NginxLogEntry
        {
            RemoteAddress = match.Groups["ip"].Value,
            Timestamp = timestamp,
            Method = match.Groups["method"].Value,
            Resource = match.Groups["resource"].Value,
            Protocol = protocol,
            StatusCode = int.Parse(match.Groups["status"].Value),
            ResponseSize = long.Parse(match.Groups["bytes"].Value)
        };

        return true;
    }
}