using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class KeyBindingTests
{
    // 直接讀 XR Device Simulator 的 .inputactions，列出它用到的所有鍵盤按鍵（不要手寫清單）
    static IEnumerable<KeyCode> SimulatorKeys()
    {
        string file = Directory.GetFiles("Assets/Samples", "XR Device Simulator Controls.inputactions", SearchOption.AllDirectories).Single();
        foreach (Match m in Regex.Matches(File.ReadAllText(file), @"<Keyboard>/(\w+)"))
        {
            string k = m.Groups[1].Value;
            if (k.Length == 1 && char.IsDigit(k[0])) yield return KeyCode.Alpha0 + (k[0] - '0');
            else if (k == "leftCtrl") yield return KeyCode.LeftControl;
            else if (k == "rightCtrl") yield return KeyCode.RightControl;
            else yield return (KeyCode)System.Enum.Parse(typeof(KeyCode), k, true);
        }
    }

    [Test] public void SimulatorKeyList_IncludesEscape() => CollectionAssert.Contains(SimulatorKeys().ToList(), KeyCode.Escape);

    [Test] public void NoGameplayKeyOverlapsSimulator() =>
        CollectionAssert.IsEmpty(MarketGame.GameplayKeys.Intersect(SimulatorKeys()));

    [Test] public void SourceUsesOnlyGameplayKeys()   // MarketGame / MarketUI 裡出現的 KeyCode 都要列在 GameplayKeys
    {
        foreach (var f in new[] { "Assets/Scripts/MarketGame.cs", "Assets/Scripts/MarketUI.cs" })
            foreach (Match m in Regex.Matches(File.ReadAllText(f), @"KeyCode\.(\w+)"))
                CollectionAssert.Contains(MarketGame.GameplayKeys, (KeyCode)System.Enum.Parse(typeof(KeyCode), m.Groups[1].Value), f);
    }
}
