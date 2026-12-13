using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ComfortTests
{
    // 使用者要求：拿掉移動／轉頭時四周變黑的舒適暈影（PC 展示不需要）
    [Test] public void Scene_HasNoActiveTunnelingVignette()
    {
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        Assert.AreEqual(0, Object.FindObjectsOfType<TunnelingVignetteController>().Length);
    }
}
