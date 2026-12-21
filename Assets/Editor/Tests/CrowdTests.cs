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

    // 從畫面外出現、走到畫面外消失：起點和終點都在入口外或盡頭牌樓外
    [Test] public void Routes_StartAndEndOffstage()
    {
        bool Off(Vector3 p) => p.z < MarketLayout.EntranceZ - 3f || p.z > MarketLayout.PlazaEndZ + 3f;
        foreach (var r in MarketCrowd.Routes())
        {
            Assert.IsTrue(Off(r[0]), "start " + r[0]);
            Assert.IsTrue(Off(r[r.Length - 1]), "end " + r[r.Length - 1]);
        }
    }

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
