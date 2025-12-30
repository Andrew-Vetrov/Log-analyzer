using System.Globalization;
using Logs.Exceptions;

namespace Logs.CLI;

public static class CliParser
{
    public static CliOptions Parse(string[] args)
    {
        var paths = new List<string>();
        string? output = null;
        var format = "json";
        DateTimeOffset? from = null;
        DateTimeOffset? to = null;

        for (var i = 0; i < args.Length; i++)
        {
            if (!args[i].StartsWith('-'))
            {
                continue;
            }

            switch (args[i])
            {
                case "--path":
                case "-p":
                    if (i + 1 == args.Length)
                    {
                        throw new InvalidUsageException($"Missing required parameter after: {args[i]}");
                    }

                    for (var j = i + 1; j < args.Length; j++)
                    {
                        if (args[j].StartsWith('-'))
                        {
                            break;
                        }

                        paths.Add(args[j]);
                    }

                    break;

                case "--output":
                case "-o":
                    if (i + 1 == args.Length)
                    {
                        throw new InvalidUsageException($"Missing required parameter after: {args[i]}");
                    }

                    output = args[++i];
                    break;

                case "--format":
                case "-f":
                    if (i + 1 == args.Length)
                    {
                        throw new InvalidUsageException($"Missing required parameter after: {args[i]}");
                    }

                    format = args[++i];
                    break;

                case "--from":
                    if (i + 1 == args.Length)
                    {
                        throw new InvalidUsageException($"Missing required parameter after: {args[i]}");
                    }

                    from = DateTimeOffset.Parse(args[++i], null, DateTimeStyles.RoundtripKind);
                    break;

                case "--to":
                    if (i + 1 == args.Length)
                    {
                        throw new InvalidUsageException($"Missing required parameter after: {args[i]}");
                    }

                    to = DateTimeOffset.Parse(args[++i], null, DateTimeStyles.RoundtripKind);
                    break;

                default:
                    throw new InvalidUsageException($"Unsupported parameter: {args[i]}");
            }
        }

        if (paths.Count == 0 || output is null)
        {
            throw new InvalidUsageException("Paths and output are required");
        }

        return new CliOptions(
            paths,
            output,
            format.ToLowerInvariant(),
            from,
            to
        );
    }
}