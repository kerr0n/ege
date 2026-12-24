using Xunit;

namespace ege.Tests;

public class ServerMemoryTests
{
    private static ServerMemory FillMemory(params int[] sizes)
    {
        var memory = new ServerMemory(100);
        for (int i = 0; i < sizes.Length; i++)
        {
            memory.Store(new Request(new TimeOnly(8, i), 1, sizes[i]));
        }

        return memory;
    }

    [Fact]
    public void TwoLargestBackups()
    {
        var memory = FillMemory(60, 90, 70, 80, 55);

        Assert.Equal(170, memory.GetTwoBackupSum());
    }

    [Fact]
    public void StoreTest()
    {
        var memory = new ServerMemory(100);

        memory.Store(new Request(new TimeOnly(8, 0), 1, 60));

        Assert.Equal(60, memory.UsedKb);
    }

    [Fact]
    public void StoreOverflowTest()
    {
        var memory = new ServerMemory(100);

        memory.Store(new Request(new TimeOnly(8, 0), 1, 60));
        memory.Store(new Request(new TimeOnly(9, 0), 1, 70));

        Assert.Equal(70, memory.UsedKb);
    }
}
