using System.Linq;
using NUnit.Framework;

public class BarkerTests
{
    static StallInfo[] All => MarketData.Rows.SelectMany(r => r).ToArray();

    [Test] public void EveryNonFacilityStall_HasLines()
    {
        foreach (var s in All.Where(s => s.kind != StallKind.Facility))
            Assert.GreaterOrEqual(BarkerLines.For(s).Length, 1, s.name);
    }

    [Test] public void Facility_HasNoLines()
    {
        foreach (var s in All.Where(s => s.kind == StallKind.Facility))
            Assert.AreEqual(0, BarkerLines.For(s).Length, s.name);
    }

    [Test] public void Lines_HaveNoUnfilledPlaceholders()
    {
        foreach (var s in All)
            foreach (var l in BarkerLines.For(s))
            {
                StringAssert.DoesNotContain("{", l, s.name); StringAssert.DoesNotContain("}", l, s.name);
                Assert.LessOrEqual(l.Length, 16, l);   // 泡泡一行放得下
            }
    }

    [Test] public void ShouldBark_Rules()
    {
        Assert.IsTrue(Barker.ShouldBark(4, 10, 8, 0));
        Assert.IsFalse(Barker.ShouldBark(6, 10, 8, 0));
        Assert.IsFalse(Barker.ShouldBark(4, 5, 8, 0));
        Assert.IsFalse(Barker.ShouldBark(4, 10, 8, 2));
    }
}
