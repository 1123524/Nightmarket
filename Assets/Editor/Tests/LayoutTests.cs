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

    // 模擬器 Q/E 會讓頭上下移動：頭高要拉回 1.2–2.0 m
    [Test] public void OriginCorrection_HeadTooHigh_PullsDown() =>
        Assert.AreEqual(MarketLayout.MaxHeadHeight - 3f, MarketLayout.OriginCorrection(new Vector3(MarketLayout.StreetAX, 3f, 10f)).y, 1e-4);

    [Test] public void OriginCorrection_HeadBelowFloor_PushesUp() =>
        Assert.AreEqual(MarketLayout.MinHeadHeight + 0.5f, MarketLayout.OriginCorrection(new Vector3(MarketLayout.StreetAX, -0.5f, 10f)).y, 1e-4);

    [Test] public void LockCorrection_KeepsHorizontal_ClampsHeight()
    {
        var d = XRPlayer.LockCorrection(new Vector3(1f, 1.6f, 2f), new Vector3(1.5f, 2.6f, 2f));
        Assert.AreEqual(-0.5f, d.x, 1e-4); Assert.AreEqual(MarketLayout.MaxHeadHeight - 2.6f, d.y, 1e-4); Assert.AreEqual(0f, d.z, 1e-4);
    }

    // 設定預算時不能走、不能點攤位
    [Test] public void OnlyWalkingPhase_AllowsLocomotion()
    {
        foreach (MarketPhase p in System.Enum.GetValues(typeof(MarketPhase)))
            Assert.AreEqual(p == MarketPhase.Walking, MarketGame.LocomotionFor(p), p.ToString());
    }
}
