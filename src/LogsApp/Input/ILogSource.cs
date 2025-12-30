namespace Logs.Input;

public interface ILogSource
{
    string SourceName { get; }
    IEnumerable<string> ReadLines();
}