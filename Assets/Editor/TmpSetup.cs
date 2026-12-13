using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// TextMeshPro 準備：匯入 TMP Essentials（講義 1.3 的 Import TMP Essentials），並用 Noto Sans TC 建動態中文字型
public static class TmpSetup
{
    public const string FontPath = "Assets/ThirdParty/Fonts/NotoSansTC-Bold.ttf";
    public const string FontAssetPath = "Assets/ThirdParty/Fonts/NotoSansTC-Bold SDF.asset";
    const string Essentials = "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage";

    [MenuItem("Night Market/Setup TextMeshPro")]
    public static void Run()
    {
        // ImportPackage 是非同步的：第一次只匯入 Essentials，再執行一次才建字型
        if (!Directory.Exists("Assets/TextMesh Pro"))
        {
            AssetDatabase.ImportPackage(Essentials, false);
            Debug.Log("[TmpSetup] TMP Essentials imported; run again to create the font asset");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath) != null) return;

        var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        var fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
        fa.name = "NotoSansTC-Bold SDF";
        AssetDatabase.CreateAsset(fa, FontAssetPath);
        fa.material.name = fa.name + " Material";
        fa.atlasTexture.name = fa.name + " Atlas";
        AssetDatabase.AddObjectToAsset(fa.material, fa);
        AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
    }
}
