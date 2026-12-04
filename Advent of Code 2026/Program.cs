using Advent_of_Code_2026.Day_1;
using Advent_of_Code_2026.Day_2;
using Advent_of_Code_2026.Day_3;
using Advent_of_Code_2026.Utilities;
using System.Diagnostics;

namespace Advent_of_Code_2026;

public static class Program
{
    #region Fields
    private static readonly IDay[] _Days = [
        new Day1(),
        new Day2(),
        new Day3()];
    #endregion


    #region Methods
    public static void Main()
    {
        Console.WriteLine("===================\nAdvent of Code 2026\n===================\n");

        Stopwatch stopwatch = new();
        stopwatch.Start();

        foreach (IDay day in _Days)
        {
            Console.WriteLine($"\n--- Day {day.Number}: {day.Name} ---");
            Console.WriteLine($"    Part One: {day.SolveTask1()}");
            Console.WriteLine($"    Part Two: {day.SolveTask2()}");
        }

        stopwatch.Stop();

        Console.WriteLine("\n\nDone! :D");
        Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds}ms");
    }
    #endregion
}