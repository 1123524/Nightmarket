using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KeyBindingTests
{
    [Test] public void NoGameplayKeyOverlapsSimulator()
    {
        var simulator = new[] { KeyCode.Tab, KeyCode.Q, KeyCode.E, KeyCode.G, KeyCode.T, KeyCode.Y, KeyCode.Space, KeyCode.LeftShift, KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };
        CollectionAssert.IsEmpty(MarketGame.GameplayKeys.Intersect(simulator));
    }

    [Test] public void SourceUsesOnlyGameplayKeys()   // MarketGame / MarketUI 裡出現的 KeyCode 都要列在 GameplayKeys
    {
        foreach (var f in new[] { "Assets/Scripts/MarketGame.cs", "Assets/Scripts/MarketUI.cs" })
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText(f), @"KeyCode\.(\w+)"))
                CollectionAssert.Contains(MarketGame.GameplayKeys, (KeyCode)System.Enum.Parse(typeof(KeyCode), m.Groups[1].Value), f);
    }
}
