using Logs.Infrastructure;

namespace Logs.Input;

public class RemoteLogSource(string url) : ILogSource
{
    public string SourceName => url;

    public IEnumerable<string> ReadLines()
    {
        using var stream = HttpDownloader.OpenRead(url);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream)
        {
            yield return reader.ReadLine()!;
        }
    }
}