using NUnit.Framework;

public class MarketDataTests
{
    [Test] public void Rows_HasFourRows() => Assert.AreEqual(4, MarketData.Rows.Length);
}
