using System.Collections.Generic;
using UnityEngine;

// 路人外觀變化：統一身高再隨機 ±8%、隨機換衣服顏色（只換衣服部位，皮膚頭髮不動）
// 人物只有 14 種，靠這些變化讓同一個模型不容易被認出來
public static class CrowdLook
{
    public const float TargetHeight = 1.8f;
    static readonly string[] ClothingParts = { "cloth", "hoodie", "pants", "shirt", "suit", "coat", "shorts", "vest", "cloak", "skirt" };
    static readonly Dictionary<GameObject, float> heights = new Dictionary<GameObject, float>();
    static readonly int ColorId = Shader.PropertyToID("_Color");

    public static bool IsClothing(string part)
    {
        string p = part.ToLowerInvariant();
        foreach (var c in ClothingParts) if (p.Contains(c)) return true;
        return false;
    }

    public static float HeightScale(float modelHeight, float target) => target / modelHeight;

    // 模型（T-pose）的身高，每種模型只量一次
    static float ModelHeight(GameObject model, GameObject instance)
    {
        if (heights.TryGetValue(model, out float h)) return h;
        var rs = instance.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return TargetHeight;
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        h = Mathf.Max(0.5f, b.size.y / Mathf.Max(0.01f, instance.transform.lossyScale.y));
        heights[model] = h;
        return h;
    }

    public static void Apply(GameObject model, GameObject instance)
    {
        float s = HeightScale(ModelHeight(model, instance), TargetHeight) * Random.Range(0.92f, 1.08f);
        instance.transform.localScale = Vector3.one * s;

        if (Random.value < 0.3f) return;   // 三成保留原本衣服顏色
        var tint = Color.HSVToRGB(Random.value, Random.Range(0.35f, 0.7f), Random.Range(0.8f, 1f));
        var block = new MaterialPropertyBlock();
        foreach (var r in instance.GetComponentsInChildren<Renderer>())
        {
            if (!IsClothing(r.gameObject.name)) continue;
            r.GetPropertyBlock(block);
            block.SetColor(ColorId, tint);
            r.SetPropertyBlock(block);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCache() => heights.Clear();
}
