// Advent of Code 2026 - Day01]

using System;
using HelperFunctions;

namespace Day01;

public static class Day01
{
    public static int PartOne(string filePath)
    {
        Dictionary<int, int> idCounts = new();
        foreach (string line in File.ReadLines(filePath))
        {
            int id = int.Parse(line);
            if (idCounts.ContainsKey(id))
            {
                idCounts[id] += 1;
            }
            else
            {
                idCounts[id] = 1;
            }
        }
        List<int> mostCommonIds = idCounts.OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key).ToList();
        return (int)mostCommonIds.Aggregate(1.0, (a, b) => a * b);

    }

    public static int PartTwo(string filePath)
    {
        Dictionary<int, int> idCounts = new();
        foreach (string line in File.ReadLines(filePath))
        {
            int id = int.Parse(line);
            if (idCounts.ContainsKey(id))
            {
                idCounts[id] += 1;
            }
            else
            {
                idCounts[id] = 1;
            }
        }
        List<int> mostCommonIds = idCounts.OrderBy(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key).ToList();
        return (int)mostCommonIds.Aggregate(1.0, (a, b) => a * b);

    }
}
