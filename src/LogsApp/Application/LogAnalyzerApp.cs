using System.Collections.Immutable;
using Logs.CLI;
using Logs.Filtering;
using Logs.Input;
using Logs.Output;
using Logs.Parsing;
using Logs.Statistics;
using Serilog;

namespace Logs.Application;

public class LogAnalyzerApp(StatisticsCollector statisticsCollector)
{
    public ExitCode Run(string[] args)
    {
        try
        {
            var options = CliParser.Parse(args);
            var filter = new DateRangeFilter(options.From, options.To);
            var sources = LogSourceFactory.CreateSources(options.Paths).ToList();

            foreach (var source in sources)
            {
                Log.Information("Reading source: {Source}", source.SourceName);

                foreach (var line in source.ReadLines())
                {
                    if (!NginxLogParser.TryParse(line, out var entry))
                    {
                        Log.Warning("Failed to parse log line");
                        continue;
                    }

                    if (!filter.IsMatch(entry))
                    {
                        continue;
                    }

                    statisticsCollector.Add(entry);
                }
            }

            var stats = statisticsCollector.BuildResult(
                sources.Select(s => s.SourceName.Split('\\', '/').Last()).ToImmutableList());

            var writer = OutputWriterFactory.Create(options.Format);
            writer.Write(stats, options.OutputPath);

            Log.Information("Report written to {Path}", options.OutputPath);
            return ExitCode.Success;
        }
        catch (ArgumentException ex)
        {
            Log.Error(ex, "Invalid usage");
            return ExitCode.InvalidUsage;
        }
    }
}