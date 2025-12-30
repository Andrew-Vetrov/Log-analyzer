using Logs.Parsing;

namespace Logs.Filtering;

public class DateRangeFilter(DateTimeOffset? from, DateTimeOffset? to)
{
    public bool IsMatch(NginxLogEntry entry)
    {
        if (from.HasValue && entry.Timestamp < from)
        {
            return false;
        }

        return !to.HasValue || !(entry.Timestamp > to);
    }
}