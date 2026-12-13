using System.Linq;
using NUnit.Framework;

public class MarketDataTests
{
    static readonly string[][] Expected =
    {
        new[] { "豪大雞排","珍珠奶茶","射氣球","臭豆腐","大腸包小腸","胡椒餅","套圈圈","地瓜球","飾品小舖","夾娃娃機" },
        new[] { "蚵仔煎","鹽酥雞","烤玉米","撈金魚","豆花冰品","雞蛋糕","糖葫蘆","滷味","刮刮樂","台灣伴手禮" },
        new[] { "古早味柑仔店","肉圓","棒球九宮格","筒仔米糕","捏麵人","用餐區","豬血糕","牛肉麵","彈珠台","公廁" },
        new[] { "自拍打卡牆","棺材板","烤肉串","花生捲冰淇淋","公仔扭蛋","廟口","滷肉飯","仙草粉圓冰","畫糖人","石頭烤地瓜" },
    };

    [Test] public void Rows_HasFourRows() => Assert.AreEqual(4, MarketData.Rows.Length);

    [Test] public void Rows_MatchKeepList()
    {
        for (int r = 0; r < 4; r++)
            CollectionAssert.AreEqual(Expected[r], MarketData.Rows[r].Select(s => s.name).ToArray(), $"row {r}");
    }

    [Test] public void StallsPerRow_IsTen() => Assert.AreEqual(10, MarketLayout.StallsPerRow);

    [Test] public void NoBasketballOrShooting() =>
        Assert.IsFalse(MarketData.Rows.SelectMany(r => r).Any(s => s.game == GameType.Basketball || s.game == GameType.Shooting));
}
