public static partial class Days
{
public static void Day2First()
{
    var program = ReadInput(2)
        .Where(c => "roygbv".Contains(c))
        .ToArray();

    var current = 0;
    long total = 0;

    foreach (var c in program)
    {
        var target = "roygbv".IndexOf(c);
        var distance = ((target - current) % 6 + 6) % 6;
        if (distance == 0) distance = 6;

        total += distance;
        current = target;
    }

    Console.WriteLine(total);
}


public static void Day2Second()
{
    const string colors = "roygbv";

    var counts = new int[6];
    foreach (var c in ReadInput(2).Where(c => colors.Contains(c)))
        counts[colors.IndexOf(c)]++;

    var current = 0;
    long total = 0;

    while (counts.Any(c => c > 0))
    {
        var best = -1;
        var bestDistance = 0;

        for (var t = 0; t < 6; t++)
        {
            if (counts[t] == 0) continue;

            var d = ((t - current) % 6 + 6) % 6;
            if (d == 0) d = 6;

            if (d > bestDistance)
            {
                bestDistance = d;
                best = t;
            }
        }

        counts[best]--;
        total += bestDistance;
        current = best;
    }

    Console.WriteLine(total);
}
}