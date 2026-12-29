namespace AdventOfCode2026.Day2;

public class Program
{

    public static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("No file was given");
            return 1;
        }

        var filePath = args[0];
        var lines = File.ReadAllLines(filePath);
        var partOne = new Solution();
        var partTwo = new Solution();
        foreach (var line in lines)
        {
            foreach (var c in line)
            {
                partOne.Traverse(c);
                partTwo.CountWP(c);
            }

            Console.WriteLine($"Part One: {partOne.TotalTraverseLength}");
            partTwo.TraverseCounted();
            Console.WriteLine($"Part Two: {partTwo.TotalTraverseLength}");

            partOne.Reset();
            partTwo.Reset();
        }
        return 0;
    }
}
