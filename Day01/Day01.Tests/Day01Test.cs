namespace Day01.Tests;

public class Day01Test
{
    // PART ONE

    [Fact]
    public void TestPartOne_ExampleInput()
    {
        Assert.Equal(186276, Day01.PartOne(@"C:\Users\calve\source\repos\aoc26\Day01\testCase1.txt"));
    }

    [Fact(Skip = "No second test case")]
    public void TestPartOne_MyTestInput()
    {
        Assert.Equal(1234, Day01.PartOne(@"C:\Users\calve\source\repos\aoc26\Day01\testCase2.txt"));
    }

    [Fact]
    public void TestPartOne_RealInput()
    {
        int answer = Day01.PartOne(@"C:\Users\calve\source\repos\aoc26\Day01\input.txt");
        Console.WriteLine("Day01 Part One answer: " + answer);
        Assert.NotEqual(0, answer);
    }

    // PART TWO

    [Fact]
    public void TestPartTwo_ExampleInput()
    {
        Assert.Equal(193050, Day01.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day01\testCase1.txt"));
    }

    [Fact(Skip = "No second test case")]
    public void TestPartTwo_MyTestInput()
    {
        Assert.Equal(1234, Day01.PartOne(@"C:\Users\calve\source\repos\aoc26\Day01\testCase2.txt"));
    }

    [Fact]
    public void TestPartTwo_RealInput()
    {
        int answer = Day01.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day01\input.txt");
        Console.WriteLine("Day01 Part Two answer: " + answer);
        Assert.NotEqual(0, answer);
    }
}
