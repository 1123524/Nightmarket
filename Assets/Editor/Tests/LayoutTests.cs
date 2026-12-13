using NUnit.Framework;
using UnityEngine;

public class LayoutTests
{
    [Test] public void OriginCorrection_InsideStreet_IsZero() =>
        Assert.AreEqual(Vector3.zero, MarketLayout.OriginCorrection(new Vector3(MarketLayout.StreetAX, 1.6f, 10f)));

    [Test] public void OriginCorrection_IntoLeftStalls_PushesRight()
    {
        var d = MarketLayout.OriginCorrection(new Vector3(MarketLayout.StreetAX - MarketLayout.WalkHalfWidth - 1f, 1.6f, 10f));
        Assert.AreEqual(1f, d.x, 1e-4);
        Assert.AreEqual(0f, d.y);
        Assert.AreEqual(0f, d.z, 1e-4);
    }
}
