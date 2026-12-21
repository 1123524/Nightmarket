using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Mixamo 匯入設定：人物和動作都設成 Humanoid，循環動作勾 Loop Time（同講義 Week 13 3.3）
public class MixamoImport : AssetPostprocessor
{
    public const string Root = "Assets/ThirdParty/Mixamo/";
    public const string CharDir = Root + "Characters";
    public const string AnimDir = Root + "Animations";
    public const string TextureDir = CharDir + "/Textures";

    static readonly string[] Looping = { "Walking", "Idle", "LookAround", "SadIdle", "Sitting", "Talking" };

    // 改了匯入設定就加 1，Unity（包括組員的電腦）會自動重新匯入這些檔案
    public override uint GetVersion() => 2;

    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith(Root)) return;
        var imp = (ModelImporter)assetImporter;
        imp.animationType = ModelImporterAnimationType.Human;
        imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        // 人物檔只要模型；動作檔才要動畫
        imp.importAnimation = assetPath.StartsWith(AnimDir);
    }

    void OnPreprocessAnimation()
    {
        if (!assetPath.StartsWith(AnimDir)) return;
        var imp = (ModelImporter)assetImporter;
        string name = Path.GetFileNameWithoutExtension(assetPath).Replace("Anim_", "");
        bool loop = Looping.Contains(name);
        var clips = imp.defaultClipAnimations;
        foreach (var c in clips)
        {
            c.loopTime = loop;
            // 不能 Bake Into Pose：Mixamo 走路不是原地版，烘進姿勢後身體每輪往前滑 1.45 m 再跳回來
            // （人物看起來「走一下就不見、又回到原處」）。留在 root motion，applyRootMotion=false 時直接丟掉
            c.lockRootPositionXZ = false;
        }
        imp.clipAnimations = clips;
    }

    // 抽出來的貼圖：最大 1024（原檔 4K 太吃記憶體），Normal 貼圖標成 Normal Map
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(TextureDir)) return;
        var imp = (TextureImporter)assetImporter;
        imp.maxTextureSize = 1024;
        if (assetPath.Contains("_Normal")) imp.textureType = TextureImporterType.NormalMap;
    }

    // 講義 3.3.2 的 Extract Textures：把人物 FBX 內嵌的貼圖抽到 Textures 資料夾
    [MenuItem("Night Market/Extract Mixamo Textures")]
    public static void ExtractTextures()
    {
        Directory.CreateDirectory(TextureDir);
        foreach (var path in Directory.GetFiles(CharDir, "*.fbx"))
        {
            var imp = (ModelImporter)AssetImporter.GetAtPath(path.Replace('\\', '/'));
            imp.ExtractTextures(TextureDir);
        }
        AssetDatabase.Refresh();
        foreach (var path in Directory.GetFiles(CharDir, "*.fbx"))
            AssetDatabase.ImportAsset(path.Replace('\\', '/'), ImportAssetOptions.ForceUpdate);
    }
}
