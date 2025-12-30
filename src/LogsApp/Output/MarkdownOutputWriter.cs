using System.Net;
using System.Text;
using Logs.Statistics;

namespace Logs.Output;

public class MarkdownOutputWriter : IOutputWriter
{
    public void Write(LogStatistics s, string outputPath)
    {
        var sb = new StringBuilder();

        sb.AppendLine("#### Общая информация\n");
        sb.AppendLine("|        Метрика        |     Значение |");
        sb.AppendLine("|:---------------------:|-------------:|");
        sb.AppendLine($"|       Файл(-ы)        | {string.Join(", ", s.Files.Select(f => $"`{f}`"))} |");
        sb.AppendLine($"|  Количество запросов  | {FormatNumber(s.TotalRequestsCount)} |");
        sb.AppendLine($"| Средний размер ответа | {FormatNumber((long)Math.Round(s.ResponseSize.Average))}b |");
        sb.AppendLine($"|  95p размера ответа   | {FormatNumber((long)Math.Round(s.ResponseSize.P95))}b |");

        sb.AppendLine("\n#### Запрашиваемые ресурсы\n");
        sb.AppendLine("|     Ресурс      | Количество |");
        sb.AppendLine("|:---------------:|-----------:|");

        foreach (var r in s.Resources)
        {
            sb.AppendLine($"| `{r.Resource}` | {FormatNumber(r.TotalRequestsCount)} |");
        }

        sb.AppendLine("\n#### Коды ответа\n");
        sb.AppendLine("| Код |          Имя          | Количество |");
        sb.AppendLine("|:---:|:---------------------:|-----------:|");

        foreach (var c in s.ResponseCodes.OrderBy(c => c.Code))
        {
            sb.AppendLine(
                $"| {c.Code} | {GetStatusName(c.Code)} | {FormatNumber(c.TotalResponsesCount)} |");
        }

        File.WriteAllText(outputPath, sb.ToString());
    }

    private static string FormatNumber(long value)
    {
        return value.ToString("N0").Replace(",", "_");
    }

    private static string GetStatusName(int code)
    {
        return Enum.IsDefined(typeof(HttpStatusCode), code)
            ? ((HttpStatusCode)code).ToString().Replace("_", " ")
            : "Unknown";
    }
}