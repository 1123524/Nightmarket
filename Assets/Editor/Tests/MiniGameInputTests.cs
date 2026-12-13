using System.IO;
using NUnit.Framework;

public class MiniGameInputTests
{
    // 小遊戲要用 XR 射線＋Trigger（模擬器左鍵），不能直接讀滑鼠
    [Test] public void MiniGames_DoNotReadMouseDirectly()
    {
        foreach (var f in Directory.GetFiles("Assets/Scripts", "*.cs"))
        {
            if (!f.EndsWith("Game.cs") || f.EndsWith("MarketGame.cs")) continue;
            string src = File.ReadAllText(f);
            StringAssert.DoesNotContain("Input.GetMouse", src, f);
            StringAssert.DoesNotContain("Input.mousePosition", src, f);
        }
    }
}
