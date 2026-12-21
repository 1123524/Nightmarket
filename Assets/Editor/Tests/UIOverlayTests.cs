using NUnit.Framework;
using UnityEngine.Rendering;

// 使用者（12/21）：商店說明面板被攤位上的鍋子、鼓擋住。選單和 HUD 一律畫在場景物件上面（不做深度測試）
public class UIOverlayTests
{
    [Test] public void OverlayMaterial_IgnoresDepth() =>
        Assert.AreEqual((int)CompareFunction.Always, UIOverlay.Material.GetInt("unity_GUIZTestMode"));

    [Test] public void OverlayMaterial_UsesUIShader() =>
        Assert.AreEqual("UI/Default", UIOverlay.Material.shader.name);
}
