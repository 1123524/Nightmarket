using System.IO;
using NUnit.Framework;

// 使用者（12/21）：Shift 加速時沒辦法同時轉頭——模擬器把 Shift 當「操作左手把」，滑鼠改成動手把。
// 改成：Shift 不再切手把，而是加速（一般走路模式，右鍵＋滑鼠照樣轉頭）。
public class SprintTests
{
    const string Sim = "Assets/Samples/XR Interaction Toolkit/2.6.4/XR Device Simulator/";

    // 模擬器說明面板會讀「操作左手把」的按鍵，不能空著：改成左 Alt（Mac 的 Option）
    [Test] public void ManipulateLeft_HoldKeyIsLeftAlt() =>
        StringAssert.Contains("\"path\": \"<Keyboard>/leftAlt\"", File.ReadAllText(Sim + "XR Device Simulator Controls.inputactions"));

    [Test] public void Shift_IsNotBoundInSimulator()
    {
        foreach (var f in Directory.GetFiles(Sim, "*.inputactions"))
            StringAssert.DoesNotContain("<Keyboard>/leftShift", File.ReadAllText(f), f);
    }

    // 模擬器 WASD 速度 = 0.2 × 倍率；走路 2.4 m/s、按住 Shift 4 m/s
    [Test] public void WalkSpeed() => Assert.AreEqual(2.4f, 0.2f * XRPlayer.KeyboardMultiplier(false), 1e-4f);
    [Test] public void SprintSpeed() => Assert.AreEqual(4f, 0.2f * XRPlayer.KeyboardMultiplier(true), 1e-4f);
}
