using System.IO;
using NUnit.Framework;

public class BuildSafetyTests
{
    // 打包後沒被引用的 shader 會被剝掉，Shader.Find 會回傳 null（Mac 版實測 Barker 因此丟例外）
    [Test] public void RuntimeScripts_DoNotUseShaderFind()
    {
        foreach (var f in Directory.GetFiles("Assets/Scripts", "*.cs"))
            StringAssert.DoesNotContain("Shader.Find", File.ReadAllText(f), f);
    }
}
