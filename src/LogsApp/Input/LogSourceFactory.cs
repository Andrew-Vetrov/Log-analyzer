using Logs.Infrastructure;

namespace Logs.Input;

public static class LogSourceFactory
{
    public static IEnumerable<ILogSource> CreateSources(IEnumerable<string> paths)
    {
        foreach (var path in paths)
        {
            if (Uri.TryCreate(path, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                yield return new RemoteLogSource(path);
            }
            else
            {
                var files = Directory.GetFiles(
                    Path.GetDirectoryName(path) ?? ".",
                    Path.GetFileName(path));

                if (files.Length == 0)
                {
                    throw new ArgumentException($"File not found: {path}");
                }

                foreach (var file in Directory.GetFiles(
                             Path.GetDirectoryName(path) ?? ".",
                             Path.GetFileName(path)))
                {
                    if (!FileSystem.FileExists(file))
                    {
                        throw new ArgumentException($"File not found: {file}");
                    }

                    yield return new LocalFileLogSource(file);
                }
            }
        }
    }
}