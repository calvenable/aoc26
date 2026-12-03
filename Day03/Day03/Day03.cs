// Advent of Code 2026 - Day03

using System;
using HelperFunctions;

namespace Day03;

public static class Day03
{
    public static int PartOne(string filePath)
    {
        int totalSquares = 0;
        int maxYIndex, maxXIndex;

        List<List<Point2D>> treesByY = new();
        int y = 0;
        foreach (string line in File.ReadLines(filePath))
        {
            treesByY.Add(new List<Point2D>());
            int x = 0;
            foreach (char c in line)
            {
                if (c == '#')
                {
                    treesByY[y].Add(new Point2D(x, y));
                }
                x++;
            }
            y++;
        }
        maxYIndex = y - 1;

        // Take each pair of trees in treesByY and see if y + square side length
        // has the same pair
        for (int yCoord = 0; yCoord < treesByY.Count; yCoord++)
        {
            if (treesByY[yCoord].Count == 0)
            {
                continue;
            }
            for (int xIndex = 0; xIndex < treesByY[yCoord].Count - 1; xIndex++)
            {
                Point2D firstPoint = treesByY[yCoord][xIndex];
                for (int xIndex2 = xIndex + 1; xIndex2 < treesByY[yCoord].Count; xIndex2++)
                {
                    Point2D secondPoint = treesByY[yCoord][xIndex2];
                    int squareSideLength = secondPoint.x - firstPoint.x;
                    if (yCoord + squareSideLength > maxYIndex)
                    {
                        break;
                    }
                    bool x1Match = false, x2Match = false;
                    foreach (Point2D possibleMatch in treesByY[yCoord + squareSideLength])
                    {
                        if (possibleMatch.x == firstPoint.x)
                        {
                            x1Match = true;
                        }
                        if (possibleMatch.x == secondPoint.x)
                        {
                            x2Match = true;
                        }
                    }
                    if (x1Match && x2Match)
                    {
                        totalSquares++;
                    }
                }
            }
        }

        return totalSquares;
    }

    public static int PartTwo(string filePath)
    {
        int totalSquares = 0;
        int maxYIndex, maxXIndex;

        List<List<int>> treesByY = new();
        int y = 0;
        foreach (string line in File.ReadLines(filePath))
        {
            treesByY.Add(new List<int>());
            int x = 0;
            foreach (char c in line)
            {
                if (c == '#')
                {
                    treesByY[y].Add(x);
                }
                x++;
            }
            y++;
            maxXIndex = x - 1;
        }
        maxYIndex = y - 1;

        for (int startY = 0; startY < treesByY.Count; startY++)
        {
            for (int startXIndex = 0;  startXIndex < treesByY[startY].Count; startXIndex++)
            {
                Point2D startingTree = new(treesByY[startY][startXIndex], startY);
                for (int nextY = startY; nextY < treesByY.Count; nextY++)
                {
                    for (int nextXIndex = 0; nextXIndex < treesByY[nextY].Count; nextXIndex++)
                    {
                        if (treesByY[nextY][nextXIndex] <= startingTree.x)
                        {
                            continue;
                        }
                        Point2D nextTree = new(treesByY[nextY][nextXIndex], nextY);
                        if (hasSquare(startingTree, nextTree, treesByY))
                        {
                            totalSquares += 1;
                        }
                    }
                }
            }
        }

        return totalSquares;
    }

    private static bool hasSquare(Point2D treeA, Point2D treeB, List<List<int>> treesByY)
    {
        // Vector from tree A to B
        Point2D vector = treeB.Subtract(treeA);
        Point2D nextVector = vector.Flip().Multiply(new Point2D(-1, 1));
        Point2D treeC = treeB.Add(nextVector);
        if (treeC.y < 0 || treeC.y >= treesByY.Count || treeC.x < 0
            || !treesByY[treeC.y].Contains(treeC.x))
        {
            return false;
        }
        nextVector = nextVector.Flip().Multiply(new Point2D(-1, 1));
        Point2D treeD = treeC.Add(nextVector);
        return (treeD.y >= 0
            && treeD.y < treesByY.Count
            && treeD.x >= 0
            && treesByY[treeD.y].Contains(treeD.x));
    }
}
