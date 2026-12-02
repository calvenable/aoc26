// Advent of Code 2026 - Day02

using System;
using HelperFunctions;

namespace Day02;

public static class Day02
{
    public static int PartOne(string filePath)
    {
        string program = "";
        foreach (string line in File.ReadLines(filePath))
        {
            program += line;
        }

        return calculateDistanceMoved(program);
    }

    private static int calculateDistanceMoved(string program)
    {
        int distanceMoved = 0;
        char currentWaypoint = 'r';
        foreach (char c in program)
        {
            distanceMoved += distanceBetween(currentWaypoint, c);
            currentWaypoint = c;
        }

        return distanceMoved;
    }

    private static int distanceBetween(char waypoint1, char waypoint2)
    {
        string waypoints = "roygbv";
        if (waypoint1.Equals(waypoint2))
        {
            return 6;
        }
        int startIndex = waypoints.IndexOf(waypoint1);
        int endIndex = waypoints.IndexOf(waypoint2);
        return mod(endIndex - startIndex, 6);
    }

    /// <summary>
    /// Modulus function that rolls negative numbers around to be positive.
    /// e.g. -2 % 6 = 4
    /// </summary>
    /// <param name="x">the number to operate on</param>
    /// <param name="m">The base</param>
    /// <returns>x % m with negative roll round.</returns>
    private static int mod(int x, int m)
    {
        return (x % m + m) % m;
    }

    public static int PartTwo(string filePath)
    {
        string program = "";
        foreach (string line in File.ReadLines(filePath))
        {
            program += line;
        }
        string order = "rvbgyo";
        string bestProgram = "";
        foreach (char c in order)
        {
            bestProgram += String.Concat(Enumerable.Repeat(c, program.Count(c)));
        }

        return calculateDistanceMoved(bestProgram);
    }
}
