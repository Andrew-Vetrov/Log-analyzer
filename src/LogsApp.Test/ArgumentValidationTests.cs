using Logs.CLI;
using Logs.Exceptions;
using Logs.Input;
using Xunit.Abstractions;

namespace Logs.Test;

public class ArgumentValidationTests(ITestOutputHelper testOutputHelper)
{
    public static TheoryData<string, string> Test4ArgumentsSource => new() { { "2025.01.01 10:30", "today" } };

    public static TheoryData<string, string> Test6ArgumentsSource => new() { { "markdown", "./results.txt" }, { "json", "./results.md" }, { "adoc", "./results.ad1" } };

    [Fact(DisplayName = "На вход передан несуществующий локальный файл")]
    public void Test1_OnInputWithNonExistentLocalFile()
    {
        var path = "./nonexistent.log";
        var ex = Assert.Throws<ArgumentException>(() =>
        {
            foreach (var _ in LogSourceFactory.CreateSources([path])) { }
        });
        Assert.Contains("File not found", ex.Message);
    }

    [Fact(DisplayName = "На вход передан несуществующий удаленный файл")]
    public void Test2_OnInputWithNonExistentRemoteFile()
    {
        const string url = "http://localhost/nonexistent.log";
        var remote = new RemoteLogSource(url);
        Assert.ThrowsAny<Exception>(() =>
        {
            foreach (var _ in remote.ReadLines()) { }
        });
    }

    [Theory(DisplayName = "На вход передан файл в неподдерживаемом формате")]
    [InlineData(".docx")]
    public void Test3_OnInputWithUnsupportedFileFormat(string extension)
    {
        var path = $"./file{extension}";
        File.WriteAllText(path, "test");
        try
        {
            var ex = Assert.Throws<InvalidUsageException>(() =>
            {
                var options = new CliOptions([path], "./out.json", "json", DateTimeOffset.Now, DateTimeOffset.MaxValue);
                testOutputHelper.WriteLine(options.ToString());
            });
            Assert.Contains("does not end", ex.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory(DisplayName = "На вход переданы невалидные параметры --from / --to")]
    [MemberData(nameof(Test4ArgumentsSource))]
    public void Test4_OnInputWithInvalidFromOrToParameters(string from, string to)
    {
        var ex = Assert.Throws<FormatException>(() =>
        {
            var options = new CliOptions(["./file.log"], "./out.json", "json", DateTimeOffset.Parse(from), DateTimeOffset.Parse(to));
            testOutputHelper.WriteLine(options.ToString());
        });
        Assert.Contains("The string 'today' was not recognized", ex.Message);
    }

    [Theory(DisplayName = "Результаты запрошены в неподдерживаемом формате")]
    [InlineData("txt")]
    public void Test5_OnInputWithUnsupportedOutputFormat(string format)
    {
        var ex = Assert.Throws<InvalidUsageException>(() =>
        {
            var options = new CliOptions(["./file.log"], "./out.txt", format, DateTimeOffset.Now, DateTimeOffset.MaxValue);
            testOutputHelper.WriteLine(options.ToString());
        });
        Assert.Contains("unsupported", ex.Message.ToLower());
    }

    [Theory(DisplayName = "По пути в аргументе --output указан файл с некорректным расширением")]
    [MemberData(nameof(Test6ArgumentsSource))]
    public void Test6_OnOutputArgumentHasIncorrectExtension(string format, string output)
    {
        Assert.Throws<InvalidUsageException>(() =>
        {
            var options = new CliOptions(["./file.log"], output, format, DateTimeOffset.Now, DateTimeOffset.MaxValue);
            testOutputHelper.WriteLine(options.ToString());
        });
    }

    [Fact(DisplayName = "По пути в аргументе --output уже существует файл")]
    public void Test7_OnOutputArgumentPointsToFileThatAlreadyExists()
    {
        var path = "./existing_file.json";
        File.WriteAllText(path, "test");
        try
        {
            var ex = Assert.Throws<ArgumentException>(() =>
            {
                var options = new CliOptions(["./file.log"], path, "json", DateTimeOffset.Now, DateTimeOffset.MaxValue);
                testOutputHelper.WriteLine(options.ToString());
            });
            Assert.Contains("Output file exists", ex.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory(DisplayName = "На вход не передан обязательный параметр")]
    [InlineData("--path")]
    [InlineData("--output")]
    [InlineData("--format")]
    [InlineData("-p")]
    [InlineData("-o")]
    [InlineData("-f")]
    public void Test8_OnMissingRequiredParameter(string argument)
    {
        var ex = Assert.Throws<InvalidUsageException>(() =>
        {
            CliParser.Parse([argument]);
        });

        Assert.Contains("Missing required parameter", ex.Message);
    }

    [Theory(DisplayName = "На вход передан неподдерживаемый параметр")]
    [InlineData("--input")]
    [InlineData("--filter")]
    public void Test9_OnUnsupportedParameterProvided(string argument)
    {
        var args = new[] { argument, "value", "--path", "./file.log", "--output", "./out.json" };

        var ex = Assert.Throws<InvalidUsageException>(() =>
        {
            CliParser.Parse(args);
        });

        Assert.Contains("Unsupported parameter", ex.Message);
    }


    [Fact(DisplayName = "На вход передан параметр --from, значение которого больше, чем --to")]
    public void Test10_WhenFromParameterIsGreaterThanToParameter()
    {
        var from = DateTimeOffset.Parse("2025-12-31");
        var to = DateTimeOffset.Parse("2025-01-01");
        var ex = Assert.Throws<InvalidUsageException>(() =>
        {
            var options = new CliOptions(["./file.log"], "./out.json", "json", from, to);
            testOutputHelper.WriteLine(options.ToString());
        });
        Assert.Contains("from must be <", ex.Message);
    }
}