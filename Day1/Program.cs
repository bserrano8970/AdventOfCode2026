/**
 * Advent of Code 2026 - Day One
 * 
 * Given a list of IDs, sort them by their frequencies
 * and print the product of either:
 * - Part One: The 3 most frequent IDs
 * - Part Two: The 3 rarest IDs
 */
namespace AdventOfCode2026.Day1;

public class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("No file specified");
            return 1;
        }
        try
        {
            foreach (var filePath in args)
            {
                var lines = File.ReadAllLines(filePath);
                var solution = new Solution(lines);
                Console.WriteLine($"File Path: {filePath}");
                Console.WriteLine($"Part One: {solution.SolvePartOne()}");
                Console.WriteLine($"Part One: {solution.SolvePartTwo()}");
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Unexpected Exception: {e.Data}");
            return 1;
        }
        return 0;
    }
}
