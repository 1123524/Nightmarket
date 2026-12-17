using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// 檢查招牌排版用：站在街上看幾個招牌，各拍一張（SMOKE_DIR 指定輸出資料夾）
public static class SignShots
{
    public static void Run()
    {
        string dir = System.Environment.GetEnvironmentVariable("SMOKE_DIR") ?? "Builds/SignShots";
        Directory.CreateDirectory(dir);
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        var texts = Object.FindObjectsOfType<Text>();
        Shoot(dir, "sign_beef", texts.First(t => t.text == "牛肉麵").canvas.transform, 4.5f, 0.75f);
        Shoot(dir, "sign_grass", texts.First(t => t.text == "仙草粉圓冰").canvas.transform, 4.5f, 0.75f);
        Shoot(dir, "menu_beef", texts.First(t => t.text.Contains("牛肉麵  ")).canvas.transform, 3.2f, 0f);
        Shoot(dir, "menu_tea", texts.First(t => t.text.Contains("珍珠奶茶  ")).canvas.transform, 3.2f, 0f);
        Shoot(dir, "turn_sign", texts.First(t => t.text.Contains("轉進另一條")).canvas.transform, 4f, 0f);
        EditorApplication.Exit(0);
    }

    // 站在字的正面（-forward 那側）、眼睛 1.6 m 高，往字看
    static void Shoot(string dir, string name, Transform target, float dist, float lift)
    {
        var pos = target.position - target.forward * dist;
        pos.y = 1.6f;
        var go = new GameObject("ShotCam");
        var cam = go.AddComponent<Camera>();
        cam.fieldOfView = 60;
        go.transform.position = pos;
        go.transform.LookAt(target.position + Vector3.down * lift);
        var rt = new RenderTexture(1600, 900, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
        File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG());
        RenderTexture.active = null;
        Object.DestroyImmediate(go);
    }
}
