namespace AdventOfCode2026.Day2;

public class Solution
{
    private enum Waypoint
    {
        RED = 'r',
        ORANGE = 'o',
        YELLOW = 'y',
        GREEN = 'g',
        BLUE = 'b',
        VIOLET = 'v'
    }

    // Internal tracking - MAP_ORDER and Counts must be of the same length
    private static readonly Waypoint[] MAP_ORDER = { Waypoint.RED, Waypoint.ORANGE, Waypoint.YELLOW, Waypoint.GREEN, Waypoint.BLUE, Waypoint.VIOLET };
    private int[] Counts = { 0, 0, 0, 0, 0, 0 };
    private int Idx { get; set => field = value % MAP_ORDER.Length; }

    // Target Solution
    public int TotalTraverseLength { get; set; }

    private void Traverse(Waypoint wp)
    {
        int traversed = 0;
        while (wp != MAP_ORDER[Idx])
        {
            Idx++;
            traversed++;
        }

        if (traversed == 0)
        {
            traversed = MAP_ORDER.Length;
        }

        TotalTraverseLength += traversed;
    }

    public void CountWP(char wpc)
    {
        Waypoint wp = (Waypoint)wpc;
        if (!Enum.IsDefined(wp))
        {
            return;
        }

        for (int i = 0; i < MAP_ORDER.Length; i++)
        {
            if (MAP_ORDER[i] == wp)
            {
                Counts[i]++;
            }
        }
    }

    public void Traverse(char wpc)
    {
        Waypoint wp = (Waypoint)wpc;
        if (!Enum.IsDefined(wp))
        {
            return;
        }

        Traverse(wp);
    }

    public void TraverseCounted()
    {
        var tgtIdx = Idx;
        for (int i = 0; i < MAP_ORDER.Length; i++)
        {
            var count = Counts[tgtIdx];
            if (count != 0)
            {
                Traverse(MAP_ORDER[tgtIdx]);
                count--;

            }

            TotalTraverseLength += count * MAP_ORDER.Length;
            // Do this modulo to get a positive remainder in order to go back in the list
            tgtIdx = (tgtIdx + MAP_ORDER.Length - 1) % MAP_ORDER.Length;
        }
    }

    public void Reset()
    {
        Idx = 0;
        TotalTraverseLength = 0;
        for (int i = 0; i < Counts.Length; i++)
        {
            Counts[i] = 0;
        }
    }
}
