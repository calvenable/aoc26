namespace Day02.Tests;

public class Day02Test
{
    // PART ONE

    [Fact]
    public void TestPartOne_ExampleInput()
    {
        Assert.Equal(11, Day02.PartOne(@"C:\Users\calve\source\repos\aoc26\Day02\testCase1.txt"));
    }

    [Fact]
    public void TestPartOne_MyTestInput()
    {
        Assert.Equal(30, Day02.PartOne(@"C:\Users\calve\source\repos\aoc26\Day02\testCase2.txt"));
    }

    [Fact]
    public void TestPartOne_MyTestInput2()
    {
        Assert.Equal(35, Day02.PartOne(@"C:\Users\calve\source\repos\aoc26\Day02\testCase3.txt"));
    }

    [Fact]
    public void TestPartOne_RealInput()
    {
        int answer = Day02.PartOne(@"C:\Users\calve\source\repos\aoc26\Day02\input.txt");
        Console.WriteLine("Day02 Part One answer: " + answer);
        Assert.NotEqual(0, answer);
    }

    // PART TWO

    [Fact]
    public void TestPartTwo_ExampleInput()
    {
        Assert.Equal(32, Day02.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day02\testCase4.txt"));
    }

    [Fact]
    public void TestPartTwo_MyTestInput()
    {
        Assert.Equal(55, Day02.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day02\testCase5.txt"));
    }

    [Fact]
    public void TestPartTwo_MyTestInput2()
    {
        Assert.Equal(103, Day02.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day02\testCase6.txt"));
    }

    [Fact]
    public void TestPartTwo_RealInput()
    {
        int answer = Day02.PartTwo(@"C:\Users\calve\source\repos\aoc26\Day02\input.txt");
        Console.WriteLine("Day02 Part Two answer: " + answer);
        Assert.NotEqual(0, answer);
    }
}
