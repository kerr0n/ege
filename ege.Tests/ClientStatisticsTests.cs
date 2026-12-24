using Xunit;

namespace ege.Tests;

public class ClientStatisticsTests
{
    [Fact]
    public void GetTopClientId()
    {
        var statistics = new ClientStatistics();
        statistics.Add(new Request(new TimeOnly(8, 0), 17, 40));
        statistics.Add(new Request(new TimeOnly(9, 0), 25, 70));
        statistics.Add(new Request(new TimeOnly(10, 0), 17, 35));

        Assert.Equal(17, statistics.GetTopClientId());
    }

    [Fact]
    public void CountWholeDay()
    {
        var statistics = new ClientStatistics();
        statistics.Add(new Request(new TimeOnly(9, 0), 1, 90));
        statistics.Add(new Request(new TimeOnly(12, 0), 2, 60));
        statistics.Add(new Request(new TimeOnly(23, 59, 59), 2, 40));

        Assert.Equal(2, statistics.GetTopClientId());
    }
}
