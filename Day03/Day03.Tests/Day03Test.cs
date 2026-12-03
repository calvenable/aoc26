namespace Day03.Tests;

public class Day03Test
{
    // PART ONE

    [Fact]
    public void TestPartOne_ExampleInput()
    {
        Assert.Equal(1, Day03.PartOne(@"C:\Users\calve\source\repos\aoc26\Day03\testCase1.txt"));
    }

    [Fact]
    public void TestPartOne_MyTestInput()
    {
        Assert.Equal(2, Day03.PartOne(@"C:\Users\calve\source\repos\aoc26\Day03\testCase2.txt"));
    }

    [Fact]
    public void TestPartOne_MyTestInput3()
    {
        Assert.Equal(5, Day03.PartOne(@"C:\Users\calve\source\repos\aoc26\Day03\testCase3.txt"));
    }

    [Fact]
    public void TestPartOne_RealInput()
    {
        int answer = Day03.PartOne(@"C:\Users\calve\source\repos\aoc26\Day03\input.txt");
        Console.WriteLine("Day03 Part One answer: " + answer);
        Assert.NotEqual(0, answer);
    }

    // PART TWO

    [Fact]
    public void TestPartTwo_ExampleInput()
    {
        Assert.Equal(5, Day03.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day03\testCase1.txt"));
    }

    [Fact]
    public void TestPartTwo_MyTestInput()
    {
        Assert.Equal(6, Day03.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day03\testCase3.txt"));
    }

    [Fact]
    public void TestPartTwo_MyTestInput4()
    {
        Assert.Equal(6, Day03.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day03\testCase4.txt"));
    }

    [Fact]
    public void TestPartTwo_RealInput()
    {
        int answer = Day03.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day03\input.txt");
        Console.WriteLine("Day03 Part Two answer: " + answer);
        Assert.NotEqual(0, answer);
    }
}
