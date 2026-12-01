using System;
using System.IO;
using System.Linq;

public class Day1
{
    private static readonly string inputFile = "day1.txt";
    public static void First()
    {
        var ids = File.ReadAllText(inputFile)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse);

        var result = ids
            .GroupBy(id => id)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .Aggregate(1L, (acc, id) => acc * id);

        Console.WriteLine(result);
    }
    public static void Second()
    {
        var ids = File.ReadAllText(inputFile)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse);

        var result = ids
            .GroupBy(id => id)
            .OrderBy(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .Aggregate(1L, (acc, id) => acc * id);

        Console.WriteLine(result);
    }
}