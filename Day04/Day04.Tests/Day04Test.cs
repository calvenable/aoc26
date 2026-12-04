namespace Day04.Tests;

public class Day04Test
{
    // PART ONE

    [Fact]
    public void TestPartOne_ExampleInput()
    {
        Assert.Equal(5, Day04.PartOne(@"C:\Users\calve\source\repos\aoc26\Day04\testCase1.txt"));
    }

    [Fact]
    public void TestPartOne_MyTestInput()
    {
        Assert.Equal(6, Day04.PartOne(@"C:\Users\calve\source\repos\aoc26\Day04\testCase2.txt"));
    }

    [Fact]
    public void TestPartOne_MyTestInput3()
    {
        Assert.Equal(16, Day04.PartOne(@"C:\Users\calve\source\repos\aoc26\Day04\testCase3.txt"));
    }

    [Fact]
    public void TestPartOne_RealInput()
    {
        int answer = Day04.PartOne(@"C:\Users\calve\source\repos\aoc26\Day04\input.txt");
        Console.WriteLine("Day04 Part One answer: " + answer);
        Assert.NotEqual(0, answer);
    }

    // PART TWO

    [Fact]
    public void TestPartTwo_ExampleInput()
    {
        Assert.Equal(16, Day04.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day04\testCase4.txt"));
    }

    [Fact(Skip = "No second test case")]
    public void TestPartTwo_MyTestInput()
    {
        Assert.Equal(1234, Day04.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day04\testCase2.txt"));
    }

    [Fact]
    public void TestPartTwo_RealInput()
    {
        int answer = Day04.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day04\input.txt");
        Console.WriteLine("Day04 Part Two answer: " + answer);
        Assert.NotEqual(0, answer);
    }
}
