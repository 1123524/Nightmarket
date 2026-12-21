using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 把所有 Mixamo 人物排成一排拍一張，檢查外觀和 Humanoid 骨架（SMOKE_DIR 指定輸出）
public static class CharShots
{
    public static void Run()
    {
        MixamoImport.ExtractTextures();
        string dir = System.Environment.GetEnvironmentVariable("SMOKE_DIR") ?? "Builds/CharShots";
        Directory.CreateDirectory(dir);
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        var paths = Directory.GetFiles(MixamoImport.CharDir, "Char_*.fbx").OrderBy(p => p).ToArray();
        for (int i = 0; i < paths.Length; i++)
        {
            var path = paths[i].Replace('\\', '/');
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var go = (GameObject)Object.Instantiate(asset);
            go.transform.position = new Vector3((i - (paths.Length - 1) / 2f) * 1.1f, 0, 0);
            go.transform.rotation = Quaternion.Euler(0, 180, 0);
            var anim = go.GetComponent<Animator>();
            var r = go.GetComponentsInChildren<Renderer>();
            var b = r[0].bounds; foreach (var x in r) b.Encapsulate(x.bounds);
            var mats = r.Select(x => x.gameObject.name);
            Debug.Log($"[Char] {i} {Path.GetFileNameWithoutExtension(path)} human={(anim && anim.avatar && anim.avatar.isHuman)} height={b.size.y:F2} tris={r.OfType<SkinnedMeshRenderer>().Sum(s => s.sharedMesh.triangles.Length / 3)} mats={string.Join(",", mats)}");
        }
        var cam = Camera.main;
        float fx = float.Parse(System.Environment.GetEnvironmentVariable("CHAR_X") ?? "0", System.Globalization.CultureInfo.InvariantCulture);
        float fd = float.Parse(System.Environment.GetEnvironmentVariable("CHAR_D") ?? "9", System.Globalization.CultureInfo.InvariantCulture);
        cam.transform.position = new Vector3(fx, 1.0f, -fd);
        cam.transform.rotation = Quaternion.identity;
        cam.fieldOfView = 40;
        var rt = new RenderTexture(2400, 700, 24);
        cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
        var tex = new Texture2D(2400, 700, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 2400, 700), 0, 0);
        File.WriteAllBytes(Path.Combine(dir, "characters.png"), tex.EncodeToPNG());
        EditorApplication.Exit(0);
    }
}
