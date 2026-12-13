using NUnit.Framework;

public class CrowdTests
{
    // 使用者要求：不要逛街路人（Mixamo 人物種類少，重複性太高）。排隊客人與老闆保留
    [Test] public void NoStreetWalkers() => Assert.AreEqual(0, MarketBuilder.CrowdCount);
}
