public static partial class Days
{
    private static string ReadInput(int day)
    {
        return File.ReadAllText($"Inputs/day{day}.txt");
    }
}