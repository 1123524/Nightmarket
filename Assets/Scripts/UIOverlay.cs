using UnityEngine;
using UnityEngine.Rendering;

// 選單和 HUD 畫在場景物件上面：攤位上的鍋子、鼓比面板近時不會擋住字（VR 選單常用做法）
public static class UIOverlay
{
    static Material material;
    public static Material Material
    {
        get
        {
            if (material == null)
            {
                material = new Material(Canvas.GetDefaultCanvasMaterial()) { name = "UI Overlay" };   // 不用依名稱找 shader：輸出版本可能被剝掉
                material.SetInt("unity_GUIZTestMode", (int)CompareFunction.Always);
            }
            return material;
        }
    }
}
