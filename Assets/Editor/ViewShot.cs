using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 從指定位置和方向拍一張場景（VIEW="x,y,z,yaw"，SMOKE_DIR 輸出），檢查視線範圍用
public static class ViewShot
{
    public static void Run()
    {
        string dir = System.Environment.GetEnvironmentVariable("SMOKE_DIR") ?? "Builds/ViewShot";
        Directory.CreateDirectory(dir);
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        var v = System.Environment.GetEnvironmentVariable("VIEW").Split(',');
        float F(int i) => float.Parse(v[i], CultureInfo.InvariantCulture);
        var go = new GameObject("ShotCam");
        var cam = go.AddComponent<Camera>();
        cam.fieldOfView = 70;
        go.transform.SetPositionAndRotation(new Vector3(F(0), F(1), F(2)), Quaternion.Euler(0, F(3), 0));
        var rt = new RenderTexture(1600, 900, 24);
        cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
        var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
        File.WriteAllBytes(Path.Combine(dir, "view.png"), tex.EncodeToPNG());
        EditorApplication.Exit(0);
    }
}
