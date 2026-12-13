using UnityEngine;
using UnityEngine.UI;

// Week 13 講義的面板與按鈕樣式：圓角（UISprite, Sliced）、深藍底、天藍外框；按鈕白→天藍→綠
public static class UIStyle
{
    public static readonly Color DarkBlue = new Color(0.06f, 0.1f, 0.26f, 0.94f);
    public static readonly Color SkyBlue = new Color(0.53f, 0.81f, 0.98f, 1f);
    public static readonly Color Green = new Color(0.35f, 0.8f, 0.4f, 1f);
    public static readonly Color ButtonText = new Color(0.08f, 0.1f, 0.2f, 1f);

    public static void Panel(Image img, Sprite sprite)
    {
        Rounded(img, sprite);
        img.color = DarkBlue;
        var o = img.GetComponent<Outline>() ?? img.gameObject.AddComponent<Outline>();
        o.effectColor = SkyBlue;
        o.effectDistance = new Vector2(20, -20);
    }

    // tint：不能買的按鈕維持灰色，其他一律白底
    public static void Button(Button b, Sprite sprite, Color? tint = null)
    {
        var img = (Image)b.targetGraphic ?? b.GetComponent<Image>();
        b.targetGraphic = img;
        Rounded(img, sprite);
        img.color = tint ?? Color.white;
        var c = b.colors;
        c.normalColor = Color.white;
        c.highlightedColor = SkyBlue;
        c.selectedColor = Color.white;
        c.pressedColor = Green;
        b.colors = c;
    }

    static void Rounded(Image img, Sprite sprite)
    {
        if (sprite == null) return;
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 0.25f;
    }
}
