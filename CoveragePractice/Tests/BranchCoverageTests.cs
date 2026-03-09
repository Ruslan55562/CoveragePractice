namespace CoveragePractice.Tests;

[TestFixture]
public class BranchCoverageTests
{
    [TestCase(5, -1, 0, 1)]
    [TestCase(5, -1, 5, 2)]
    [TestCase(5, 6, 1, 3)]
    [TestCase(5, 2, 1, 4)]
    [TestCase(2, 0, 1, 5)]
    public void BranchCoverage(int a, int b, int c, int expected)
    {
        Assert.AreEqual(expected, CoverageExample.Func(a, b, c));
    }
}
