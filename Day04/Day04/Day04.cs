// Advent of Code 2026 - Day04

using System;
using System.Text;
using HelperFunctions;

namespace Day04;

public static class Day04
{
    public static int PartOne(string filePath)
    {
        int instructionsNeeded = 0;
        foreach (string line in File.ReadLines(filePath))
        {
            int differentInstructions = line.Replace("?", "").Distinct().Count();
            if (differentInstructions < 2)
            {
                instructionsNeeded++;
                continue;
            }

            bool testSequenceValid = false;
            for (int sequenceLength = differentInstructions; sequenceLength < line.Length;  sequenceLength++)
            {
                // ?r ?? y? b
                // __|__|__|__
                string testSequence = String.Concat(Enumerable.Repeat('?', sequenceLength));
                testSequenceValid = true;
                int chunksNeeded = (int)Math.Ceiling(line.Length / (double)sequenceLength);
                for (int chunk = 0; chunk < chunksNeeded; chunk++)
                {
                    for (int chunkIndex = 0; chunkIndex < sequenceLength; chunkIndex++)
                    {
                        int lineIndex = chunk * sequenceLength + chunkIndex;
                        if (lineIndex > line.Length - 1)
                        {
                            break;
                        }
                        if (line[lineIndex] == '?')
                        {
                            continue;
                        }
                        if (testSequence[chunkIndex] == '?' 
                            || line[lineIndex] == testSequence[chunkIndex])
                        {
                            testSequence = ReplaceAt(testSequence, chunkIndex, line[lineIndex]);
                            continue;
                        }
                        testSequenceValid = false;
                    }
                    if (!testSequenceValid)
                    {
                        break;
                    }
                }
                if (testSequenceValid)
                {
                    instructionsNeeded += sequenceLength;
                    break;
                }
            }
            if (!testSequenceValid)
            {
                instructionsNeeded += line.Length;
            }
        }

        return instructionsNeeded;
    }

    private static string ReplaceAt(string myString, int index, char newChar)
    {
        StringBuilder sb = new StringBuilder(myString);
        sb[index] = newChar;
        return sb.ToString();
    }

    public static int PartTwo(string filePath)
    {
        StringBuilder sb = new();
        foreach (string line in File.ReadLines(filePath))
        {
            sb.Append(line);
        }
        string barcode = sb.ToString();

        int instructionsNeeded = 0;
        int differentInstructions = barcode.Replace("?", "").Distinct().Count();
        if (differentInstructions < 2)
        {
            instructionsNeeded++;
        }

        bool testSequenceValid = false;
        for (int sequenceLength = differentInstructions; sequenceLength < barcode.Length; sequenceLength++)
        {
            // ?r ?? y? b
            // __|__|__|__
            string testSequence = String.Concat(Enumerable.Repeat('?', sequenceLength));
            testSequenceValid = true;
            int chunksNeeded = (int)Math.Ceiling(barcode.Length / (double)sequenceLength);
            for (int chunk = 0; chunk < chunksNeeded; chunk++)
            {
                for (int chunkIndex = 0; chunkIndex < sequenceLength; chunkIndex++)
                {
                    int lineIndex = chunk * sequenceLength + chunkIndex;
                    if (lineIndex > barcode.Length - 1)
                    {
                        break;
                    }
                    if (barcode[lineIndex] == '?')
                    {
                        continue;
                    }
                    if (testSequence[chunkIndex] == '?'
                        || barcode[lineIndex] == testSequence[chunkIndex])
                    {
                        testSequence = ReplaceAt(testSequence, chunkIndex, barcode[lineIndex]);
                        continue;
                    }
                    testSequenceValid = false;
                }
                if (!testSequenceValid)
                {
                    break;
                }
            }
            if (testSequenceValid)
            {
                instructionsNeeded += sequenceLength;
                break;
            }
        }
        if (!testSequenceValid)
        {
            instructionsNeeded += barcode.Length;
        }

        return instructionsNeeded;
    }
}
