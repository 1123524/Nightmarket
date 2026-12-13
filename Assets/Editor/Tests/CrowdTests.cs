using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public class CrowdTests
{
    // 使用者要求：場景裡只留老闆和導覽員，不要逛街路人、也不要排隊客人（人物重複性太高）
    [Test] public void NoStreetWalkers() => Assert.AreEqual(0, MarketBuilder.CrowdCount);

    [Test] public void Scene_HasNoCrowdObject()
    {
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        Assert.IsNull(Object.FindObjectOfType<MarketCrowd>());
    }

    // 看不見的隊伍：自己補到 2–4 人、不必等客人走到櫃台就會叫號，玩家點餐仍要等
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
