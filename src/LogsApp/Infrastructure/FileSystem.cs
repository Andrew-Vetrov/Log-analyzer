namespace Logs.Infrastructure;

public static class FileSystem
{
    public static bool FileExists(string path)
    {
        return File.Exists(path);
    }

    public static void EnsureCanWrite(string path)
    {
        if (File.Exists(path))
        {
            throw new ArgumentException("Output file exists");
        }

        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            throw new ArgumentException("Directory does not exist");
        }
    }
}