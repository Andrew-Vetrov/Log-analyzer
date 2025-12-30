using System.Net;

namespace Logs.Infrastructure;

public static class HttpDownloader
{
    public static Stream OpenRead(string url)
    {
        var client = new HttpClient();
        var resp = client.GetAsync(url).Result;

        if (resp.StatusCode == HttpStatusCode.NotFound)
        {
            throw new ArgumentException("Remote file not found (404)");
        }

        resp.EnsureSuccessStatusCode();
        return resp.Content.ReadAsStream();
    }
}