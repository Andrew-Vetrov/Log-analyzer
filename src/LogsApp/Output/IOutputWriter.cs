using Logs.Statistics;

namespace Logs.Output;

public interface IOutputWriter
{
    void Write(LogStatistics statistics, string path);
}