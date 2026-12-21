using NUnit.Framework;

// 使用者（12/21）：Shift+W 加速後放開鍵盤，人還一直往前衝。
// 原因：先放開 Shift 時，XR Device Simulator 不再更新手把搖桿，搖桿卡在「往前推」。
public class StickMoveTests
{
    [Test] public void Simulator_ShiftAndWHeld_Moves() => Assert.IsTrue(XRPlayer.StickMoveAllowed(true, true, true));
    [Test] public void Simulator_KeysReleased_Stops() => Assert.IsFalse(XRPlayer.StickMoveAllowed(true, true, false));
    [Test] public void Simulator_ShiftReleasedFirst_Stops() => Assert.IsFalse(XRPlayer.StickMoveAllowed(true, false, true));
    [Test] public void RealHeadset_AlwaysUsesStick() => Assert.IsTrue(XRPlayer.StickMoveAllowed(false, false, false));
}
