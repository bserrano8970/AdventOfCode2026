namespace AdventOfCode2026.Day1;

public class Solution
{
    private const int MIN_NUM_ENTRIES_REQ = 3;
    private string[] lines { get; set; }
    private int[] sortedFreq { get; set; }
    public Solution(string[] lines)
    {
        this.lines = lines;
        var idToFreq = InitializeEntryArray(1024);
        foreach (var line in lines)
        {
            var id = 0;
            if (!int.TryParse(line, out id))
                continue;
            idToFreq[id].Count++;
        }

        sortedFreq = idToFreq.Where(x => x.Count != 0)
                             .OrderByDescending(x => x.Count)
                             .Select(x => x.Id)
                             .ToArray();
        if (sortedFreq.Length < MIN_NUM_ENTRIES_REQ)
        {
            throw new Exception("Not Enough Entries for problem");
        }

    }
    public int SolvePartOne()
    {
        return sortedFreq[0] * sortedFreq[1] * sortedFreq[2];
    }

    public int SolvePartTwo()
    {
        return sortedFreq[^1] * sortedFreq[^2] * sortedFreq[^3];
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
