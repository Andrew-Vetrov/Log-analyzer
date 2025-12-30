using Serilog;

namespace Logs.Infrastructure;

public static class LoggerFactory
{
    public static void Configure()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .CreateLogger();
    }
}