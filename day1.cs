public static partial class Days
{
    public static void Day1First()
    {
        var ids = ReadInput(1)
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

    public static void Day1Second()
    {
        var ids = ReadInput(1)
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