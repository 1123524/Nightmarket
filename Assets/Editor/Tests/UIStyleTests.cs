using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class UIStyleTests
{
    [Test] public void Button_ColorsMatchWeek13()
    {
        var go = new GameObject("b", typeof(RectTransform), typeof(Image), typeof(Button));
        var b = go.GetComponent<Button>();
        UIStyle.Button(b, null);
        Assert.AreEqual(Color.white, b.colors.normalColor);
        Assert.AreEqual(UIStyle.SkyBlue, b.colors.highlightedColor);
        Assert.AreEqual(UIStyle.Green, b.colors.pressedColor);
        Object.DestroyImmediate(go);
    }

    [Test] public void Panel_HasSkyBlueOutline()
    {
        var go = new GameObject("p", typeof(RectTransform), typeof(Image));
        UIStyle.Panel(go.GetComponent<Image>(), null);
        var o = go.GetComponent<Outline>();
        Assert.IsNotNull(o);
        Assert.AreEqual(UIStyle.SkyBlue, o.effectColor);
        Assert.AreEqual(new Vector2(20, -20), o.effectDistance);
        Object.DestroyImmediate(go);
    }
}
