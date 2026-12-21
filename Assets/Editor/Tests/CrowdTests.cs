using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public class CrowdTests
{
    // 使用者（12/21）：路人和排隊的人加回來，14 個人物全部用上
    [Test] public void CrowdIsOn() { Assert.IsTrue(MarketBuilder.ShowCrowd); Assert.GreaterOrEqual(MarketBuilder.CrowdCount, 16); }

    [Test] public void Scene_CrowdUsesAllFourteenCharacters()
    {
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        var crowd = Object.FindObjectOfType<MarketCrowd>();
        Assert.IsNotNull(crowd);
        Assert.AreEqual(14, crowd.characterModels.Length);
        Assert.IsTrue(crowd.characterModels.All(m => m != null));
    }

    // 熱門攤位的隊伍要看得到（有排隊客人），不是看不見的隊伍
    [Test] public void Scene_HotStallLinesAreVisible()
    {
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        var spots = Object.FindObjectsOfType<StallQueueSpot>();
        Assert.AreEqual(MarketData.HotStalls.Length, spots.Length);
        Assert.IsTrue(spots.All(s => !s.invisibleLine));
    }

    // 之前的問題：路人走一段又折回原處。路線要單向：沒有迴轉（相鄰兩段夾角 < 120°）
    [Test] public void Routes_NeverTurnBack()
    {
        foreach (var r in MarketCrowd.Routes())
            for (int i = 1; i < r.Length - 1; i++)
            {
                Vector3 a = (r[i] - r[i - 1]).normalized, b = (r[i + 1] - r[i]).normalized;
                Assert.Greater(Vector3.Dot(a, b), -0.5f, $"route turns back at point {i}");
            }
    }

    // 起點終點在大牌樓外，但還在地面上（牌樓外 2–3 m 地面就沒了，再遠會走在半空中）
    static bool OffstageOnGround(Vector3 p) => MarketLayout.IsAtExit(p) && MarketLayout.ClampToWalkable(p) == p;

    [Test] public void Routes_StartAndEndOffstageOnGround()
    {
        foreach (var r in MarketCrowd.Routes())
        {
            Assert.IsTrue(OffstageOnGround(r[0]), "start " + r[0]);
            Assert.IsTrue(OffstageOnGround(r[r.Length - 1]), "end " + r[r.Length - 1]);
        }
    }

    // 影片裡的問題：排隊客人在攤位旁 9 m 的街上憑空出現、買完走幾步就消失。
    // 改成從大牌樓外走來排隊，買完沿同方向走到另一頭的大牌樓外
    [Test] public void QueuePaths_ComeFromAndLeaveToOffstage()
    {
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        var spots = Object.FindObjectsOfType<StallQueueSpot>();
        Assert.IsNotEmpty(spots);
        foreach (var spot in spots)
        {
            var inPath = MarketCrowd.ApproachPath(spot);
            var outPath = MarketCrowd.LeavePath(spot);
            Assert.IsTrue(OffstageOnGround(inPath[0]), spot.name + " approach start " + inPath[0]);
            Assert.AreEqual(spot.EntryPoint, inPath[inPath.Length - 1], spot.name);
            Assert.IsTrue(OffstageOnGround(outPath[outPath.Length - 1]), spot.name + " leave end " + outPath[outPath.Length - 1]);
            // 進來和離開是同一個方向（不會走回頭）
            float inDir = Mathf.Sign(inPath[inPath.Length - 1].z - inPath[0].z);
            float outDir = Mathf.Sign(outPath[outPath.Length - 1].z - spot.ExitPoint.z);
            Assert.AreEqual(inDir, outDir, spot.name);
            AssertNoTurnBack(inPath);
            AssertNoTurnBack(new[] { spot.ExitPoint }.Concat(outPath).ToArray());
        }
    }

    static void AssertNoTurnBack(Vector3[] r)
    {
        for (int i = 1; i < r.Length - 1; i++)
        {
            Vector3 a = (r[i] - r[i - 1]).normalized, b = (r[i + 1] - r[i]).normalized;
            Assert.Greater(Vector3.Dot(a, b), -0.5f, $"turns back at point {i}: {r[i]}");
        }
    }

    // 只在玩家看不到的地方出現或消失：在鏡頭後面、畫面外、或 40 m 以外
    [TestCase(0.5f, 0.5f, 5f, false)]    // 正前方 5 m
    [TestCase(0.5f, 0.5f, -3f, true)]    // 背後
    [TestCase(1.3f, 0.5f, 5f, true)]     // 畫面右邊外
    [TestCase(0.5f, 0.5f, 45f, true)]    // 很遠
    public void HiddenInViewport(float x, float y, float z, bool expected) =>
        Assert.AreEqual(expected, MarketCrowd.HiddenInViewport(new Vector3(x, y, z)));

    // 換衣服顏色只換衣服，不換皮膚和頭髮
    [TestCase("Ch17_Shirt", true)] [TestCase("Ch08_Hoodie", true)] [TestCase("Ch41_Coat", true)]
    [TestCase("Ch38_Shorts", true)] [TestCase("Ch02_Cloth", true)] [TestCase("arissa:Cloak_Geo", true)]
    [TestCase("Ch17_Body", false)] [TestCase("Ch02_Hair", false)] [TestCase("Ch06", false)] [TestCase("Ch08_Eyelashes", false)]
    public void IsClothing(string part, bool expected) => Assert.AreEqual(expected, CrowdLook.IsClothing(part));

    // 不同人物模型高度不一（1.9–2.25），統一縮到目標身高
    [Test] public void HeightScale_NormalizesModelHeight()
    {
        Assert.AreEqual(0.8f, CrowdLook.HeightScale(2.25f, 1.8f), 1e-4f);
        Assert.AreEqual(1f, CrowdLook.HeightScale(1.8f, 1.8f), 1e-4f);
    }

    // Play 模式發現：客人從大牌樓外走來要幾十秒，攤位做得比客人來得快，隊伍會排空。
    // 派客人的速度要比做的速度快，隊伍才補得回 2–4 人
    [Test] public void CustomersArriveFasterThanServed() =>
        Assert.Less(MarketCrowd.CustomerInterval, StallQueue.SecondsPerCustomer);

    // 方案 A：路過攤位的路人可以直接加入排隊。
    // 往隊伍方向走、還沒到隊尾的可以；從對面走過來、還沒經過隊伍的也可以（沿隊伍走到隊尾）
    [Test] public void PassingWalker_CanJoin_FromEitherSideBeforePassingTheLine()
    {
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        foreach (var spot in Object.FindObjectsOfType<StallQueueSpot>())
        {
            Vector3 entry = spot.EntryPoint, dir = (spot.ExitPoint - entry).normalized;
            Assert.IsTrue(MarketCrowd.CanJoinFrom(entry - dir * 10f, dir, spot), spot.name + " upstream");
            Assert.IsFalse(MarketCrowd.CanJoinFrom(entry - dir * 10f, -dir, spot), spot.name + " walking away");
            Assert.IsFalse(MarketCrowd.CanJoinFrom(entry + dir * 3f, dir, spot), spot.name + " already past the tail");
            Assert.IsTrue(MarketCrowd.CanJoinFrom(entry + dir * 15f, -dir, spot), spot.name + " coming from the front side");
            Assert.IsFalse(MarketCrowd.CanJoinFrom(entry + dir * 50f, -dir, spot), spot.name + " too far");
            Assert.IsFalse(MarketCrowd.CanJoinFrom(entry - dir * 10f + new Vector3(12.2f, 0, 0) * Mathf.Sign(-entry.x), dir, spot), spot.name + " other street");
        }
    }

    [Test] public void InvisibleLine_RefillsAndServes()
    {
        var go = new GameObject("spot");
        var spot = go.AddComponent<StallQueueSpot>();
        spot.invisibleLine = true;
        var update = typeof(StallQueueSpot).GetMethod("Update", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        update.Invoke(spot, null);
        Assert.That(spot.Queue.Count, Is.InRange(MarketCrowd.MinQueue, MarketCrowd.MaxQueue));
        Object.DestroyImmediate(go);
    }
}
