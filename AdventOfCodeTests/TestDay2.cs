namespace AdventOfCodeTests;

[TestClass]
public sealed class TestDay2
{
    [TestMethod]
    public void TestPartOne()
    {
        var partOne = new AdventOfCode2026.Day2.Solution();
        var expectedResults = new Dictionary<string, int> { { "obbvb", 16 }, { "roygbv", 11 }, { "vbgyor", 30 }, { "vvvvvv", 35 } };
        foreach (var (line, expectedTraverse) in expectedResults)
        {
            foreach (var c in line)
            {
                partOne.Traverse(c);
            }

            Assert.AreEqual(expectedTraverse, partOne.TotalTraverseLength);
            partOne.Reset();
        }
    }

    [TestMethod]
    public void TestPartTwo()
    {
        var partTwo = new AdventOfCode2026.Day2.Solution();
        var expectedResults = new Dictionary<string, int> { { "rybryb", 32 }, { "vrvbvg", 33 }, { "groovyyoyo", 55 }, { "roygbvroygbvroygbv", 103 } };
        foreach (var (line, expectedTraverse) in expectedResults)
        {
            foreach (var c in line)
            {
                partTwo.CountWP(c);
            }

            partTwo.TraverseCounted();
            Assert.AreEqual(expectedTraverse, partTwo.TotalTraverseLength);
            partTwo.Reset();
        }
    }
}