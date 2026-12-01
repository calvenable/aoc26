namespace [DAY].Tests;

public class [DAY]Test
{
    // PART ONE

    [Fact]
    public void TestPartOne_ExampleInput()
    {
        Assert.Equal(1234, [DAY].PartOne(@"C:\Users\calve\source\repos\aoc26\[DAY]\testCase1.txt"));
    }

    [Fact(Skip = "No second test case")]
    public void TestPartOne_MyTestInput()
    {
        Assert.Equal(1234, [DAY].PartOne(@"C:\Users\calve\source\repos\aoc26\[DAY]\testCase2.txt"));
    }

    [Fact]
    public void TestPartOne_RealInput()
    {
        int answer = [DAY].PartOne(@"C:\Users\calve\source\repos\aoc26\[DAY]\input.txt");
        Console.WriteLine("[DAY] Part One answer: " + answer);
        Assert.NotEqual(0, answer);
    }

    // PART TWO

    [Fact]
    public void TestPartTwo_ExampleInput()
    {
        Assert.Equal(1234, [DAY].PartTwo(@"C:\Users\calve\source\repos\aoc26\[DAY]\testCase1.txt"));
    }

    [Fact(Skip = "No second test case")]
    public void TestPartTwo_MyTestInput()
    {
        Assert.Equal(1234, [DAY].PartOne(@"C:\Users\calve\source\repos\aoc26\[DAY]\testCase2.txt"));
    }

    [Fact]
    public void TestPartTwo_RealInput()
    {
        int answer = [DAY].PartTwo(@"C:\Users\calve\source\repos\aoc26\[DAY]\input.txt");
        Console.WriteLine("[DAY] Part Two answer: " + answer);
        Assert.NotEqual(0, answer);
    }
}
