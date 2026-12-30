namespace AdventOfCodeTests;

[TestClass]
public sealed class TestDay2
{
    [TestMethod]
    [DataRow("obbvb", 16)]
    [DataRow("roygbv", 11)]
    [DataRow("vbgyor", 30)]
    [DataRow("vvvvvv", 35)]
    public void TestPartOne(string input, int expected)
    {
        var partOne = new AdventOfCode2026.Day2.Solution();
        {
            foreach (var c in input)
            {
                partOne.Traverse(c);
            }

            Assert.AreEqual(expected, partOne.TotalTraverseLength);
            partOne.Reset();
        }
    }

    [TestMethod]
    [DataRow("rybryb", 32)]
    [DataRow("vrvbvg", 33)]
    [DataRow("groovyyoyo", 55)]
    [DataRow("roygbvroygbvroygbv", 103)]
    public void TestPartTwo(string input, int expected)
    {
        var partTwo = new AdventOfCode2026.Day2.Solution();
        foreach (var c in input)
        {
            partTwo.CountWP(c);
        }

        partTwo.TraverseCounted();
        Assert.AreEqual(expected, partTwo.TotalTraverseLength);
    }
}