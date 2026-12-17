using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class SignTests
{
    // 廣場轉彎看板的字原本是反的：World Space Canvas 要從 -forward 那側看才正，看的人站在 +z
    [Test] public void TurnSign_TextFacesPlazaSide()
    {
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        var label = Object.FindObjectsOfType<Text>().First(t => t.text.Contains("轉進另一條"));
        Assert.Less(label.canvas.transform.forward.z, -0.9f);
    }

    // 三道菜的菜單：料理方式 1 行＋每道 2 行＋3 個小空行 = 10 行
    [Test] public void MenuText_ThreeItems_IsSevenLines()
    {
        var items = MarketData.Left.First(s => s.items != null && s.items.Length == 3).items;
        Assert.AreEqual(10, MarketBuilder.MenuText("熬煮", items).Split('\n').Length);
    }
}
