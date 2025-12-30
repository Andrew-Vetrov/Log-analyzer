namespace Logs.Input;

public class LocalFileLogSource(string path) : ILogSource
{
    public string SourceName => path;

    public IEnumerable<string> ReadLines()
    {
        using var reader = new StreamReader(path);
        while (!reader.EndOfStream)
        {
            yield return reader.ReadLine()!;
        }
    }
}