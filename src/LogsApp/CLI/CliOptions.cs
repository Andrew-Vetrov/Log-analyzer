using Logs.Exceptions;
using Logs.Infrastructure;

namespace Logs.CLI;

public class CliOptions
{
    public CliOptions(
        IReadOnlyList<string> paths,
        string output,
        string format,
        DateTimeOffset? from,
        DateTimeOffset? to
    )
    {
        Paths = paths;
        OutputPath = output;
        Format = format;
        From = from;
        To = to;

        Validate();
    }

    public IReadOnlyList<string> Paths { get; }
    public string OutputPath { get; }
    public string Format { get; }
    public DateTimeOffset? From { get; }
    public DateTimeOffset? To { get; }

    private void Validate()
    {
        foreach (var path in Paths)
        {
            var lowerPath = path.ToLower();
            if (!lowerPath.EndsWith(".log") && !lowerPath.EndsWith(".txt"))
            {
                throw new InvalidUsageException($"Path '{path}' does not end with '.log' or '.txt'");
            }
        }

        if (From >= To)
        {
            throw new InvalidUsageException("from must be < to");
        }

        if (Format != "json" && Format != "markdown")
        {
            throw new InvalidUsageException("Unsupported format");
        }

        var expectedExt = Format == "json" ? ".json" : ".md";
        if (!OutputPath.EndsWith(expectedExt))
        {
            throw new InvalidUsageException("Invalid output extension");
        }

        FileSystem.EnsureCanWrite(OutputPath);
    }
}