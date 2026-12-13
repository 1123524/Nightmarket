using System.Linq;
using NUnit.Framework;

public class StallQueueTests
{
    [Test] public void TryJoin_BeyondCapacity_False()
    {
        var q = new StallQueue(2);
        Assert.IsTrue(q.TryJoin(1)); Assert.IsTrue(q.TryJoin(2)); Assert.IsFalse(q.TryJoin(3));
    }

    [Test] public void TryJoin_SameIdTwice_False()
    {
        var q = new StallQueue(5);
        Assert.IsTrue(q.TryJoin(1)); Assert.IsFalse(q.TryJoin(1)); Assert.AreEqual(1, q.Count);
    }

    [Test] public void Leave_ShiftsPositions()
    {
        var q = new StallQueue(5);
        q.TryJoin(1); q.TryJoin(2); q.TryJoin(3);
        q.Leave(1);
        Assert.AreEqual(0, q.PositionOf(2)); Assert.AreEqual(1, q.PositionOf(3)); Assert.AreEqual(-1, q.PositionOf(1));
    }

    [Test] public void Tick_ReleasesFrontAfterInterval()
    {
        var q = new StallQueue(5);
        q.TryJoin(1); q.TryJoin(2);
        Assert.IsNull(q.Tick(2.4f));
        Assert.AreEqual(1, q.Tick(0.2f));
        Assert.AreEqual(1, q.Count);
    }

    [Test] public void Tick_EmptyQueue_DoesNotBankTime()
    {
        var q = new StallQueue(5);
        q.Tick(10f);
        q.TryJoin(1);
        Assert.IsNull(q.Tick(0.1f));
    }

    [Test] public void ExtraWait_IsCountTimesSeconds()
    {
        var q = new StallQueue(5);
        q.TryJoin(1); q.TryJoin(2); q.TryJoin(3);
        Assert.AreEqual(7.5f, q.ExtraWait, 1e-4f);
    }

    [Test] public void HotStalls_ExactlyFour_AndAllExist()
    {
        CollectionAssert.AreEquivalent(new[] { "豪大雞排", "胡椒餅", "珍珠奶茶", "蚵仔煎" }, MarketData.HotStalls);
        var all = MarketData.Rows.SelectMany(r => r).ToList();
        foreach (var n in MarketData.HotStalls)
            Assert.IsTrue(all.Single(s => s.name == n).hot, n);
        Assert.AreEqual(4, all.Count(s => s.hot));
    }
}

public class QueueCustomerTests
{
    [Test] public void Front_IsFirstJoined_NullWhenEmpty()
    {
        var q = new StallQueue(5);
        Assert.IsNull(q.Front);
        q.TryJoin(7); q.TryJoin(8);
        Assert.AreEqual(7, q.Front);
    }

    // 只有站到第一格的客人才開始計時：沒到就不叫號
    [Test] public void Spot_DoesNotServe_UntilFrontArrived()
    {
        var go = new UnityEngine.GameObject("spot");
        var spot = go.AddComponent<StallQueueSpot>();
        spot.Queue.TryJoin(1);
        var update = typeof(StallQueueSpot).GetMethod("Update", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        for (int i = 0; i < 200; i++) update.Invoke(spot, null);   // deltaTime 在 EditMode 不為 0 也不會叫號
        Assert.AreEqual(0, spot.Queue.PositionOf(1));
        UnityEngine.Object.DestroyImmediate(go);
    }

    // 逛街路人不參與排隊（之前被抓去補隊伍，會一直來回走）
    [Test] public void CrowdWalker_HasNoQueueLogic()
    {
        StringAssert.DoesNotContain("StallQueueSpot", System.IO.File.ReadAllText("Assets/Scripts/CrowdWalker.cs"));
    }
}
