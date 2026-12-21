using NUnit.Framework;
using UnityEditor;

public class AnimationImportTests
{
    // 影片（12/21）：路人「走一下就不見、又回到原處」。原因是走路動畫 Bake Into Pose，
    // 身體每輪往前滑 1.45 m 再跳回來（SmokePlay 量臀部前後偏移，修好後 0.03 m）
    [Test] public void Walking_DoesNotBakeRootMotionIntoPose()
    {
        var imp = (ModelImporter)AssetImporter.GetAtPath(MixamoImport.AnimDir + "/Anim_Walking.fbx");
        Assert.IsNotNull(imp);
        foreach (var c in imp.clipAnimations) Assert.IsFalse(c.lockRootPositionXZ, c.name);
    }
}
