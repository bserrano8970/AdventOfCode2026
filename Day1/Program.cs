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
    private const int MIN_NUM_ENTRIES_REQ = 3;

    public static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("No file specified");
            return 1;
        }
        var filePath = args[0];
        var lines = File.ReadAllLines(filePath);
        var idToFreq = InitializeEntryArray(1024);
        foreach (var line in lines)
        {
            var id = 0;
            if (!int.TryParse(line, out id))
                continue;
            idToFreq[id].Count++;
        }

        var sortedFreq = idToFreq.Where(x => x.Count != 0)
                                 .OrderByDescending(x => x.Count)
                                 .Select(x => x.Id)
                                 .ToArray();
        if (sortedFreq.Length < MIN_NUM_ENTRIES_REQ)
        {
            Console.Error.WriteLine("Not Enough Entries for problem");
            return 1;
        }

        Console.WriteLine($"Part One: {sortedFreq[0] * sortedFreq[1] * sortedFreq[2]}");
        Console.WriteLine($"Part Two: {sortedFreq[^1] * sortedFreq[^2] * sortedFreq[^3]}");
        return 0;
    }

    private static Entry[] InitializeEntryArray(int count)
    {
        var entries = new Entry[count];
        for (int i = 0; i < count; i++)
        {
            entries[i].Id = i;
            entries[i].Count = 0;
        }
        return entries;
    }

    private struct Entry
    {
        public int Id;
        public int Count;
    }
}
