namespace Logs.Output;

public static class OutputWriterFactory
{
    public static IOutputWriter Create(string format)
    {
        return format switch
        {
            "json" => new JsonOutputWriter(),
            "markdown" => new MarkdownOutputWriter(),
            _ => throw new ArgumentException("Unsupported format")
        };
    }
}