using UnityEngine;

// 金魚模型：橢圓身體、頭、眼睛、背鰭、胸鰭和會擺動的大尾巴
public static class GoldfishModel
{
    static Material[] bodyMats;
    static Material tailMat, eyeMat, whiteMat;

    static Material Tinted(Material baseMat, Color c)
    {
        var m = new Material(baseMat);
        m.color = c;
        return m;
    }

    public static Transform Create(Transform parent, Material body, Material tail)
    {
        if (bodyMats == null || bodyMats[0] == null)
        {
            bodyMats = new[]
            {
                Tinted(body, new Color(1f, 0.45f, 0.05f)),   // 橘色
                Tinted(body, new Color(0.9f, 0.15f, 0.08f)), // 紅色
                Tinted(body, new Color(1f, 0.97f, 0.92f)),   // 白底（加橘色斑點）
            };
            tailMat = Tinted(tail, new Color(1f, 0.65f, 0.35f));
            eyeMat = Tinted(body, new Color(0.03f, 0.03f, 0.03f));
            whiteMat = Tinted(body, new Color(1f, 1f, 1f));
        }

        int variant = Random.Range(0, bodyMats.Length);
        var mat = bodyMats[variant];

        var fish = new GameObject("Goldfish").transform;
        fish.SetParent(parent, false);
        var bodyPivot = new GameObject("Body").transform;   // 身體樞紐，游泳時整體輕輕扭動
        bodyPivot.SetParent(fish, false);
        Part(bodyPivot, PrimitiveType.Sphere, new Vector3(0, 0, 0), new Vector3(0.07f, 0.065f, 0.13f), mat);              // 身體
        Part(bodyPivot, PrimitiveType.Sphere, new Vector3(0, 0.003f, 0.05f), new Vector3(0.06f, 0.055f, 0.06f), mat);      // 頭
        if (variant == 2)
        {
            Part(bodyPivot, PrimitiveType.Sphere, new Vector3(0.01f, 0.025f, 0.0f), new Vector3(0.045f, 0.03f, 0.06f), bodyMats[0]);   // 斑點
            Part(bodyPivot, PrimitiveType.Sphere, new Vector3(-0.012f, 0.02f, 0.045f), new Vector3(0.03f, 0.025f, 0.03f), bodyMats[1]);
        }
        foreach (var x in new[] { -0.026f, 0.026f })
        {
            Part(bodyPivot, PrimitiveType.Sphere, new Vector3(x, 0.012f, 0.068f), Vector3.one * 0.018f, whiteMat);   // 眼白
            Part(bodyPivot, PrimitiveType.Sphere, new Vector3(x * 1.15f, 0.013f, 0.074f), Vector3.one * 0.01f, eyeMat);   // 瞳孔
        }
        Part(bodyPivot, PrimitiveType.Cube, new Vector3(0, 0.035f, -0.005f), new Vector3(0.004f, 0.022f, 0.045f), tailMat, new Vector3(-15, 0, 0));   // 背鰭
        foreach (var x in new[] { -0.035f, 0.035f })
            Part(bodyPivot, PrimitiveType.Sphere, new Vector3(x, -0.01f, 0.025f), new Vector3(0.035f, 0.004f, 0.025f), tailMat, new Vector3(0, 0, x > 0 ? -25 : 25));   // 胸鰭

        // 尾巴（兩片扇形，可以擺動）
        var tailPivot = new GameObject("Tail").transform;
        tailPivot.SetParent(bodyPivot, false);
        tailPivot.localPosition = new Vector3(0, 0, -0.055f);
        // 兩片往左右攤開的扇形尾巴（從上面看得很清楚）
        foreach (var a in new[] { -28f, 28f })
            Part(tailPivot, PrimitiveType.Sphere, new Vector3(a > 0 ? 0.022f : -0.022f, 0, -0.045f), new Vector3(0.055f, 0.004f, 0.095f), tailMat, new Vector3(0, a, 0));

        var col = fish.gameObject.AddComponent<SphereCollider>();
        col.radius = 0.075f;   // 點擊範圍比魚身大一點，比較好撈
        var swim = fish.gameObject.AddComponent<FishSwim>();
        swim.tail = tailPivot;
        swim.body = bodyPivot;
        return fish;
    }

    static void Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Vector3? euler = null)
    {
        var g = GameObject.CreatePrimitive(type);
        Object.Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        if (euler.HasValue) g.transform.localEulerAngles = euler.Value;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }
}
