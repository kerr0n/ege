using Xunit;

namespace ege.Tests;

public class LogAnalyzerTests
{
    [Fact]
    public void ParseLineTest()
    {
        var analyzer = new LogAnalyzer();

        string input = """
        3 1400
        01:01:01 101 20
        03:03:03 202 110
        05:05:05 101 90
        """;

        Request[] expected =
        {
        new Request(new TimeOnly(1, 1, 1), 101, 20),
        new Request(new TimeOnly(3, 3, 3), 202, 110),
        new Request(new TimeOnly(5, 5, 5), 101, 90)
        };

        Request[] result = analyzer.ParseLine(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void AnalyzeTest()
    {
        var analyzer = new LogAnalyzer();

        Request[] requests =
        {
        new Request(new TimeOnly(8, 0), 101, 60),
        new Request(new TimeOnly(9, 0), 202, 70),
        new Request(new TimeOnly(10, 0), 101, 80),
        new Request(new TimeOnly(15, 0), 202, 90)
    };

        var result = analyzer.Analyze(requests);

        Assert.Equal((202, 150), result);
    }
}
