using Logs.Application;
using Logs.Infrastructure;
using Logs.Statistics;
using Serilog;

namespace Logs;

public static class Program
{
    public static int Main(string[] args)
    {
        LoggerFactory.Configure();

        try
        {
            var app = new LogAnalyzerApp(new StatisticsCollector());

            return (int)app.Run(args);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Unexpected fatal error");
            return (int)ExitCode.UnexpectedError;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}