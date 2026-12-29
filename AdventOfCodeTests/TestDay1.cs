namespace AdventOfCodeTests;

[TestClass]
public sealed class TestDay1
{
    [TestMethod]
    public void TestMethod1()
    {
        // Note this is the same input from sample-input.txt
        string[] sampleInput = ["57", "57", "55", "57", "76", "78",
                                "57", "45", "43", "78", "43", "76",
                                "43", "78", "57", "45", "57", "76",
                                "43","43", "76"];

        try
        {
            var soln = new AdventOfCode2026.Day1.Solution(sampleInput);
            Assert.AreEqual(186276, soln.SolvePartOne());
            Assert.AreEqual(193050, soln.SolvePartTwo());
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Caught unexpected exception: {e.Data}");
            Assert.Fail();
        }
    }
}
