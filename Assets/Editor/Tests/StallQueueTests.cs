using UnityEngine;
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
        Assert.IsNull(q.Tick(StallQueue.SecondsPerCustomer - 0.1f));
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
        Assert.AreEqual(3 * StallQueue.SecondsPerCustomer, q.ExtraWait, 1e-4f);
    }

    // 使用者選方案 A（12/21）：每位 8 秒，隊伍才補得滿；點餐時前面 3 人約等 24 秒
    [Test] public void SecondsPerCustomer_IsEight() => Assert.AreEqual(8f, StallQueue.SecondsPerCustomer);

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

    // 使用者（12/21）：點餐時「前面還有 N 位」要跟眼前看到的一樣。
    // 還在路上（大牌樓外走過來）的客人不算進隊伍，走到隊尾才加入
    static QueueCustomer NewCustomer(StallQueueSpot spot, int id, Vector3[] approach)
    {
        var go = new GameObject("customer");
        var c = go.AddComponent<QueueCustomer>();
        Assert.IsTrue(c.Begin(spot, id, approach));
        return c;
    }
    static void Tick(Object o) => o.GetType().GetMethod("Update", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(o, null);

    [Test] public void Customer_OnTheWay_IsNotInQueue()
    {
        var spot = new GameObject("spot").AddComponent<StallQueueSpot>();
        var c = NewCustomer(spot, 1, new[] { new Vector3(0, 0, -50f), new Vector3(0, 0, -40f) });
        c.transform.position = new Vector3(0, 0, -50f);
        for (int i = 0; i < 5; i++) Tick(c);
        Assert.AreEqual(0, spot.Queue.Count);
        Assert.AreEqual(1, spot.Approaching);
        // 半路被刪掉也要扣回來，不然攤位以為有人要來就不再派人（EditMode 刪物件不會呼叫 OnDestroy，手動叫）
        c.GetType().GetMethod("OnDestroy", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(c, null);
        Assert.AreEqual(0, spot.Approaching);
        Object.DestroyImmediate(c.gameObject);
        Object.DestroyImmediate(spot.gameObject);
    }

    [Test] public void Customer_JoinsQueue_WhenArrivedAtEnd()
    {
        var spot = new GameObject("spot").AddComponent<StallQueueSpot>();
        var c = NewCustomer(spot, 1, new[] { Vector3.zero });
        c.transform.position = Vector3.zero;
        Tick(c);
        Assert.AreEqual(1, spot.Queue.Count);
        Assert.AreEqual(0, spot.Approaching);
        Object.DestroyImmediate(c.gameObject);
        Object.DestroyImmediate(spot.gameObject);
    }

    // 開場就排好的客人：直接在隊伍裡
    [Test] public void Customer_AlreadyInLine_JoinsImmediately()
    {
        var spot = new GameObject("spot").AddComponent<StallQueueSpot>();
        NewCustomer(spot, 1, new Vector3[0]);
        Assert.AreEqual(1, spot.Queue.Count);
        foreach (var c in Object.FindObjectsOfType<QueueCustomer>()) Object.DestroyImmediate(c.gameObject);
        Object.DestroyImmediate(spot.gameObject);
    }

    // 逛街路人不參與排隊（之前被抓去補隊伍，會一直來回走）
    [Test] public void CrowdWalker_HasNoQueueLogic()
    {
        StringAssert.DoesNotContain("StallQueueSpot", System.IO.File.ReadAllText("Assets/Scripts/CrowdWalker.cs"));
    }
}
