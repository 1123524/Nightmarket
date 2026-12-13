using System;
using UnityEditor;
using UnityEngine;

// 攤位細節：每個攤位放上真正的料理設備（油炸鍋、鐵板、炭烤爐、湯鍋…）和看得出是什麼的商品
// 讓沒來過台灣夜市的人，一看就知道這攤在做什麼
public static partial class MarketBuilder
{
    const float T = 1.04f;   // 櫃台檯面高度

    // ---------- 材質 ----------

    static void CreateDecorMaterials()
    {
        Mat("Iron", new Color(0.16f, 0.16f, 0.17f), 0.6f, 0.2f);
        Mat("Oil", new Color(0.85f, 0.58f, 0.12f), 0.95f);
        Mat("Fried", new Color(0.86f, 0.55f, 0.18f), 0.35f);
        Mat("FriedDark", new Color(0.7f, 0.4f, 0.12f), 0.3f);
        Mat("Batter", new Color(0.95f, 0.88f, 0.7f), 0.2f);
        Mat("Coal", new Color(0.6f, 0.15f, 0.03f), 0.1f, 0f, new Color(1f, 0.3f, 0.05f) * 1.1f);
        Mat("CoalDark", new Color(0.1f, 0.08f, 0.08f));
        Mat("Flame", new Color(0.3f, 0.5f, 1f), 0f, 0f, new Color(0.25f, 0.45f, 1f) * 1.8f);
        Mat("Clay", new Color(0.72f, 0.4f, 0.25f), 0.15f);
        Mat("Sausage", new Color(0.72f, 0.2f, 0.15f), 0.5f);
        Mat("GrillMark", new Color(0.2f, 0.06f, 0.04f));
        Mat("Rice", new Color(0.96f, 0.95f, 0.9f), 0.2f);
        Mat("Corn", new Color(0.98f, 0.78f, 0.2f), 0.35f);
        Mat("CornBurnt", new Color(0.6f, 0.35f, 0.1f), 0.3f);
        Mat("Squid", new Color(0.82f, 0.45f, 0.35f), 0.4f);
        Mat("Bamboo", new Color(0.85f, 0.75f, 0.45f));
        Mat("Egg", new Color(1f, 0.82f, 0.2f), 0.4f);
        Mat("EggWhite", new Color(0.98f, 0.97f, 0.93f), 0.4f);
        Mat("Sauce", new Color(0.85f, 0.2f, 0.12f), 0.6f);
        Mat("BrownSauce", new Color(0.35f, 0.18f, 0.08f), 0.6f);
        Mat("Mayo", new Color(1f, 0.98f, 0.9f), 0.5f);
        Mat("Veg", new Color(0.25f, 0.65f, 0.2f), 0.3f);
        Mat("Cabbage", new Color(0.75f, 0.9f, 0.6f), 0.3f);
        Mat("Oyster", new Color(0.7f, 0.68f, 0.62f), 0.7f);
        Mat("Steak", new Color(0.4f, 0.18f, 0.1f), 0.4f);
        Mat("Noodle", new Color(0.95f, 0.85f, 0.6f), 0.4f);
        Mat("Bun", new Color(0.98f, 0.96f, 0.92f), 0.15f);
        Mat("BakedBun", new Color(0.78f, 0.5f, 0.22f), 0.3f);
        Mat("Pork", new Color(0.5f, 0.25f, 0.12f), 0.4f);
        Mat("Peanut", new Color(0.82f, 0.65f, 0.4f));
        Mat("Broth", new Color(0.45f, 0.28f, 0.12f), 0.8f);
        Mat("HerbalBroth", new Color(0.22f, 0.12f, 0.06f), 0.8f);
        Mat("RedBroth", new Color(0.75f, 0.15f, 0.08f), 0.8f);
        Mat("Tofu", new Color(0.95f, 0.9f, 0.75f), 0.3f);
        Mat("Paper", new Color(0.78f, 0.62f, 0.42f));
        Mat("PaperWhite", new Color(0.97f, 0.97f, 0.95f));
        Mat("Mango", new Color(1f, 0.6f, 0.1f), 0.5f);
        Mat("Snow", new Color(0.97f, 0.98f, 1f), 0.6f);
        Mat("Strawberry", new Color(0.85f, 0.08f, 0.12f), 0.9f);
        Mat("Pink", new Color(1f, 0.65f, 0.8f), 0.2f);
        Mat("Chicken", new Color(0.98f, 0.9f, 0.78f), 0.4f);
        Mat("Watermelon", new Color(0.95f, 0.25f, 0.3f), 0.4f);
        Mat("Rind", new Color(0.2f, 0.55f, 0.2f), 0.4f);
        Mat("Pineapple", new Color(1f, 0.85f, 0.25f), 0.4f);
        Mat("Guava", new Color(0.75f, 0.9f, 0.5f), 0.4f);
        Mat("Chocolate", new Color(0.3f, 0.15f, 0.08f), 0.5f);
        Mat("Banana", new Color(1f, 0.95f, 0.65f), 0.3f);
        Mat("Black", new Color(0.05f, 0.05f, 0.06f), 0.6f);
        Mat("Screen", new Color(0.2f, 0.5f, 0.9f), 0.9f, 0f, new Color(0.15f, 0.4f, 0.9f) * 0.8f);
        Mat("Silver", new Color(0.88f, 0.9f, 0.93f), 0.7f, 0.2f);
        Mat("Velvet", new Color(0.35f, 0.05f, 0.1f), 0.05f);
        Mat("RedCloth", new Color(0.75f, 0.08f, 0.06f), 0.2f);
        Mat("TeaGreen", new Color(0.2f, 0.45f, 0.25f), 0.5f);
        Mat("Pearl", new Color(0.08f, 0.05f, 0.04f), 0.85f);
        Mat("MilkTea", new Color(0.82f, 0.62f, 0.42f), 0.6f);
        Mat("PapayaMilk", new Color(1f, 0.72f, 0.45f), 0.6f);
        Mat("WinterMelon", new Color(0.55f, 0.3f, 0.12f), 0.6f);
        Mat("LemonDrink", new Color(1f, 0.93f, 0.5f), 0.6f);
        Mat("Lemon", new Color(1f, 0.9f, 0.15f), 0.5f);
        Mat("Sugarcane", new Color(0.45f, 0.55f, 0.25f), 0.3f);
        Mat("Straw", new Color(0.95f, 0.35f, 0.5f), 0.4f);
        Mat("Douhua", new Color(0.98f, 0.95f, 0.85f), 0.6f);
        Mat("Caramel", new Color(0.8f, 0.45f, 0.1f), 0.95f);
        Transparent("Cup", new Color(0.92f, 0.96f, 1f, 0.35f));
        Transparent("Ice", new Color(0.85f, 0.95f, 1f, 0.55f));
        Transparent("Jelly", new Color(1f, 0.85f, 0.4f, 0.6f));
        Transparent("Starch", new Color(1f, 1f, 0.95f, 0.5f));
        Transparent("Bubble", new Color(0.8f, 0.95f, 1f, 0.3f));

        var particle = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Particle.mat");
        if (particle == null)
        {
            particle = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(particle, MatDir + "/Particle.mat");
        }
        particle.mainTexture = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
        mats["Particle"] = particle;
        CreateStreetBMaterials();
    }

    // ---------- 小工具 ----------

    static GameObject P(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, string mat, Vector3? euler = null) =>
        Prim(type, type.ToString(), parent, pos, scale, mat, false, euler);

    static Transform G(string name, Transform parent, Vector3 pos, float yaw = 0f)
    {
        var g = Group(name, parent, pos).transform;
        g.localRotation = Quaternion.Euler(0, yaw, 0);
        return g;
    }

    // 在一個範圍內隨機擺放小東西（鹽酥雞、珍珠、花生粉…）
    static void Scatter(Transform parent, Vector3 center, Vector3 extents, int count, PrimitiveType type, Vector3 size, string mat)
    {
        for (int i = 0; i < count; i++)
        {
            var p = center + new Vector3(R(-extents.x, extents.x), R(-extents.y, extents.y), R(-extents.z, extents.z));
            P(type, parent, p, size * R(0.8f, 1.2f), mat, new Vector3(R(0, 360), R(0, 360), R(0, 360)));
        }
    }

    static ParticleSystem Fx(string name, Transform parent, Vector3 pos, Vector2 area, Color c1, Color c2,
        float size, float life, float speed, float rate, float gravity)
    {
        var go = Group(name, parent, pos);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.startColor = new ParticleSystem.MinMaxGradient(c1, c2);
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 120;
        var em = ps.emission;
        em.rateOverTime = rate;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(area.x, 0.01f, area.y);
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 1.5f));
        go.GetComponent<ParticleSystemRenderer>().sharedMaterial = mats["Particle"];
        return ps;
    }

    static void Steam(Transform p, Vector3 pos, Vector2 area) =>
        Fx("Steam", p, pos, area, new Color(1f, 1f, 1f, 0.3f), new Color(0.9f, 0.9f, 0.9f, 0.15f), 0.18f, 1.6f, 0.35f, 10f, -0.03f);

    static void Smoke(Transform p, Vector3 pos, Vector2 area) =>
        Fx("Smoke", p, pos, area, new Color(0.65f, 0.65f, 0.65f, 0.35f), new Color(0.45f, 0.45f, 0.45f, 0.2f), 0.22f, 2.2f, 0.4f, 12f, -0.04f);

    static void Bubbles(Transform p, Vector3 pos, Vector2 area) =>
        Fx("Bubbles", p, pos, area, new Color(1f, 0.97f, 0.75f, 0.9f), new Color(1f, 0.85f, 0.45f, 0.7f), 0.025f, 0.3f, 0.3f, 50f, 0f);

    static void Embers(Transform p, Vector3 pos, Vector2 area) =>
        Fx("Embers", p, pos, area, new Color(1f, 0.6f, 0.1f, 1f), new Color(1f, 0.3f, 0.05f, 1f), 0.015f, 0.7f, 0.5f, 8f, -0.05f);

    // ---------- 料理設備 ----------

    // 不鏽鋼油炸鍋：金黃油面、網籃加長柄、冒泡
    static void DeepFryer(Transform s, Vector3 pos, float width, Action<Transform> fillBasket)
    {
        var f = G("DeepFryer", s, pos);
        P(PrimitiveType.Cube, f, new Vector3(0, 0.15f, 0), new Vector3(width, 0.3f, 0.48f), "Steel");
        P(PrimitiveType.Cube, f, new Vector3(0, 0.305f, 0), new Vector3(width - 0.06f, 0.012f, 0.42f), "Oil");
        foreach (var z in new[] { -0.225f, 0.225f })
            P(PrimitiveType.Cube, f, new Vector3(0, 0.32f, z), new Vector3(width, 0.03f, 0.03f), "Steel");
        foreach (var x in new[] { -width / 2f + 0.015f, width / 2f - 0.015f })
            P(PrimitiveType.Cube, f, new Vector3(x, 0.32f, 0), new Vector3(0.03f, 0.03f, 0.48f), "Steel");
        P(PrimitiveType.Cube, f, new Vector3(0, 0.45f, -0.25f), new Vector3(width, 0.3f, 0.02f), "Steel");   // 擋油板
        // 溫度旋鈕
        for (int i = 0; i < 2; i++)
            P(PrimitiveType.Cylinder, f, new Vector3(-0.08f + i * 0.16f, 0.15f, 0.245f), new Vector3(0.05f, 0.01f, 0.05f), "Black", new Vector3(90, 0, 0));

        int baskets = width > 0.6f ? 2 : 1;
        for (int i = 0; i < baskets; i++)
        {
            float bx = baskets == 1 ? 0f : (i == 0 ? -width / 4f : width / 4f);
            var b = G("FryBasket", f, new Vector3(bx, 0.3f, 0.02f));
            float bw = Mathf.Min(0.26f, width / baskets - 0.06f), bd = 0.3f, bh = 0.1f;
            // 網籃框線
            foreach (var x in new[] { -bw / 2f, bw / 2f })
                foreach (var z in new[] { -bd / 2f, bd / 2f })
                    P(PrimitiveType.Cube, b, new Vector3(x, bh / 2f, z), new Vector3(0.006f, bh, 0.006f), "Silver");
            foreach (var z in new[] { -bd / 2f, bd / 2f })
                P(PrimitiveType.Cube, b, new Vector3(0, bh, z), new Vector3(bw, 0.006f, 0.006f), "Silver");
            foreach (var x in new[] { -bw / 2f, bw / 2f })
                P(PrimitiveType.Cube, b, new Vector3(x, bh, 0), new Vector3(0.006f, 0.006f, bd), "Silver");
            for (int k = 0; k < 6; k++)
                P(PrimitiveType.Cube, b, new Vector3(-bw / 2f + k * bw / 5f, 0.005f, 0), new Vector3(0.004f, 0.004f, bd), "Silver");
            // 長柄
            P(PrimitiveType.Cylinder, b, new Vector3(0, 0.17f, -0.27f), new Vector3(0.012f, 0.12f, 0.012f), "Silver", new Vector3(55, 0, 0));
            P(PrimitiveType.Cylinder, b, new Vector3(0, 0.25f, -0.38f), new Vector3(0.022f, 0.05f, 0.022f), "Black", new Vector3(55, 0, 0));
            fillBasket?.Invoke(b);
        }
        Bubbles(f, new Vector3(0, 0.32f, 0), new Vector2(width - 0.1f, 0.38f));
        Steam(f, new Vector3(0, 0.38f, 0), new Vector2(width - 0.2f, 0.3f));
    }

    // 黑色鐵板：鍋鏟、熱氣
    static Transform Griddle(Transform s, Vector3 pos, float w, float d)
    {
        var g = G("Griddle", s, pos);
        P(PrimitiveType.Cube, g, new Vector3(0, 0.06f, 0), new Vector3(w, 0.12f, d), "Steel");
        P(PrimitiveType.Cube, g, new Vector3(0, 0.13f, 0), new Vector3(w, 0.025f, d), "Iron");
        P(PrimitiveType.Cube, g, new Vector3(0, 0.18f, -d / 2f), new Vector3(w, 0.1f, 0.015f), "Steel");
        foreach (var x in new[] { -w / 2f, w / 2f })
            P(PrimitiveType.Cube, g, new Vector3(x, 0.17f, 0), new Vector3(0.015f, 0.08f, d), "Steel");
        // 兩支鍋鏟
        for (int i = 0; i < 2; i++)
        {
            var sp = G("Spatula", g, new Vector3(w / 2f - 0.12f - i * 0.12f, 0.15f, -d / 2f + 0.12f), 20f - i * 30f);
            P(PrimitiveType.Cube, sp, Vector3.zero, new Vector3(0.1f, 0.004f, 0.09f), "Silver");
            P(PrimitiveType.Cylinder, sp, new Vector3(0, 0.04f, -0.12f), new Vector3(0.018f, 0.08f, 0.018f), "Wood", new Vector3(60, 0, 0));
        }
        Steam(g, new Vector3(0, 0.16f, 0), new Vector2(w - 0.2f, d - 0.1f));
        return g;
    }

    // 炭烤爐：發紅的木炭、烤網、冒煙
    static Transform CharcoalGrill(Transform s, Vector3 pos, float w)
    {
        var g = G("CharcoalGrill", s, pos);
        P(PrimitiveType.Cube, g, new Vector3(0, 0.08f, 0), new Vector3(w, 0.16f, 0.32f), "Iron");
        P(PrimitiveType.Cube, g, new Vector3(0, 0.16f, 0), new Vector3(w - 0.06f, 0.02f, 0.26f), "Coal");
        Scatter(g, new Vector3(0, 0.175f, 0), new Vector3(w / 2f - 0.05f, 0.005f, 0.1f), 18, PrimitiveType.Cube, new Vector3(0.04f, 0.025f, 0.035f), "CoalDark");
        for (int i = 0; i < 7; i++)
            P(PrimitiveType.Cylinder, g, new Vector3(0, 0.205f, -0.12f + i * 0.04f), new Vector3(0.006f, w / 2f, 0.006f), "Silver", new Vector3(0, 0, 90));
        PointLight(g, new Vector3(0, 0.3f, 0.1f), new Color(1f, 0.4f, 0.1f), 0.9f, 1.4f);
        Smoke(g, new Vector3(0, 0.25f, 0), new Vector2(w - 0.1f, 0.2f));
        Embers(g, new Vector3(0, 0.2f, 0), new Vector2(w - 0.1f, 0.2f));
        return g;
    }

    // 大湯鍋：瓦斯爐火、湯面、湯勺、熱氣
    static Transform StockPot(Transform s, Vector3 pos, float radius, float height, string broth)
    {
        var p = G("StockPot", s, pos);
        P(PrimitiveType.Cylinder, p, new Vector3(0, 0.03f, 0), new Vector3(radius * 2f + 0.06f, 0.03f, radius * 2f + 0.06f), "Iron");
        P(PrimitiveType.Cylinder, p, new Vector3(0, 0.065f, 0), new Vector3(radius * 2f - 0.05f, 0.005f, radius * 2f - 0.05f), "Flame");
        P(PrimitiveType.Cylinder, p, new Vector3(0, 0.07f + height / 2f, 0), new Vector3(radius * 2f, height / 2f, radius * 2f), "Steel");
        P(PrimitiveType.Cylinder, p, new Vector3(0, 0.07f + height - 0.02f, 0), new Vector3(radius * 2f - 0.03f, 0.005f, radius * 2f - 0.03f), broth);
        foreach (var x in new[] { -radius - 0.02f, radius + 0.02f })
            P(PrimitiveType.Cube, p, new Vector3(x, 0.07f + height - 0.04f, 0), new Vector3(0.05f, 0.02f, 0.08f), "Steel");
        // 湯勺
        var ladle = G("Ladle", p, new Vector3(radius * 0.4f, 0.07f + height, 0), 30f);
        P(PrimitiveType.Cylinder, ladle, new Vector3(0, 0.12f, -0.05f), new Vector3(0.012f, 0.16f, 0.012f), "Silver", new Vector3(-20, 0, 0));
        P(PrimitiveType.Sphere, ladle, new Vector3(0, -0.02f, 0f), new Vector3(0.09f, 0.05f, 0.09f), "Silver");
        Steam(p, new Vector3(0, 0.07f + height, 0), new Vector2(radius * 1.4f, radius * 1.4f));
        return p;
    }

    static void Bowl(Transform parent, Vector3 pos, string content, float size = 1f)
    {
        var b = G("Bowl", parent, pos);
        P(PrimitiveType.Cylinder, b, new Vector3(0, 0.035f * size, 0), new Vector3(0.16f, 0.035f, 0.16f) * size, "PaperWhite");
        P(PrimitiveType.Cylinder, b, new Vector3(0, 0.07f * size, 0), new Vector3(0.145f, 0.003f, 0.145f) * size, content);
    }

    // 手搖杯：透明杯、飲料、珍珠、封口膜、粗吸管
    static void DrinkCup(Transform parent, Vector3 pos, string liquid, bool pearls, string extra = null)
    {
        var c = G("Cup", parent, pos);
        P(PrimitiveType.Cylinder, c, new Vector3(0, 0.08f, 0), new Vector3(0.085f, 0.075f, 0.085f), liquid);
        if (pearls) Scatter(c, new Vector3(0, 0.025f, 0), new Vector3(0.025f, 0.012f, 0.025f), 10, PrimitiveType.Sphere, Vector3.one * 0.018f, "Pearl");
        if (extra == "jelly") Scatter(c, new Vector3(0, 0.06f, 0), new Vector3(0.025f, 0.04f, 0.025f), 8, PrimitiveType.Cube, Vector3.one * 0.018f, "Jelly");
        P(PrimitiveType.Cylinder, c, new Vector3(0, 0.09f, 0), new Vector3(0.095f, 0.09f, 0.095f), "Cup");
        P(PrimitiveType.Cylinder, c, new Vector3(0, 0.181f, 0), new Vector3(0.097f, 0.002f, 0.097f), "Pink");
        P(PrimitiveType.Cylinder, c, new Vector3(0.012f, 0.23f, 0), new Vector3(0.016f, 0.07f, 0.016f), "Straw", new Vector3(0, 0, -8));
        if (extra == "lemon") P(PrimitiveType.Cylinder, c, new Vector3(0.04f, 0.17f, 0.03f), new Vector3(0.05f, 0.004f, 0.05f), "Lemon", new Vector3(70, 0, 0));
    }

    static void PaperBag(Transform parent, Vector3 pos, float yaw, Action<Transform> contents)
    {
        var b = G("PaperBag", parent, pos, yaw);
        P(PrimitiveType.Cube, b, new Vector3(0, 0.07f, 0), new Vector3(0.14f, 0.14f, 0.08f), "Paper");
        contents?.Invoke(b);
    }

    static Transform GlassCase(Transform s, Vector3 pos, Vector3 size)
    {
        var g = G("GlassCase", s, pos);
        P(PrimitiveType.Cube, g, new Vector3(0, 0.02f, 0), new Vector3(size.x, 0.04f, size.z), "Steel");
        P(PrimitiveType.Cube, g, new Vector3(0, size.y + 0.01f, 0), new Vector3(size.x, 0.02f, size.z), "Steel");
        P(PrimitiveType.Cube, g, new Vector3(0, size.y / 2f + 0.02f, size.z / 2f), new Vector3(size.x, size.y, 0.01f), "Glass");
        P(PrimitiveType.Cube, g, new Vector3(0, size.y / 2f + 0.02f, -size.z / 2f), new Vector3(size.x, size.y, 0.01f), "Glass");
        foreach (var x in new[] { -size.x / 2f, size.x / 2f })
        {
            P(PrimitiveType.Cube, g, new Vector3(x, size.y / 2f + 0.02f, 0), new Vector3(0.01f, size.y, size.z), "Glass");
            foreach (var z in new[] { -size.z / 2f, size.z / 2f })
                P(PrimitiveType.Cube, g, new Vector3(x, size.y / 2f + 0.02f, z), new Vector3(0.02f, size.y, 0.02f), "Steel");
        }
        P(PrimitiveType.Cube, g, new Vector3(0, size.y - 0.01f, 0), new Vector3(size.x - 0.05f, 0.01f, 0.03f), "Bulb");   // 燈條
        return g;
    }

    // ---------- 各攤的食物 ----------

    static void BuildFoodDecor(Transform s, StallInfo info)
    {
        switch (info.name)
        {
            case "豪大雞排":
                DeepFryer(s, new Vector3(-1.0f, T, 0.75f), 0.8f, b =>
                {
                    P(PrimitiveType.Cube, b, new Vector3(0, 0.03f, 0), new Vector3(0.2f, 0.02f, 0.25f), "Fried", new Vector3(0, 12, 0));
                    Scatter(b, new Vector3(0, 0.035f, 0), new Vector3(0.08f, 0.005f, 0.1f), 6, PrimitiveType.Sphere, new Vector3(0.06f, 0.02f, 0.06f), "Fried");
                });
                // 裹好粉的生雞排、做好裝袋的雞排
                var tray = G("BatterTray", s, new Vector3(-0.2f, T, 0.75f));
                P(PrimitiveType.Cube, tray, new Vector3(0, 0.02f, 0), new Vector3(0.4f, 0.04f, 0.3f), "Steel");
                for (int i = 0; i < 3; i++)
                    P(PrimitiveType.Cube, tray, new Vector3(-0.1f + i * 0.1f, 0.045f + i * 0.012f, 0), new Vector3(0.17f, 0.012f, 0.22f), "Batter", new Vector3(0, i * 15, 0));
                for (int i = 0; i < 3; i++)
                    PaperBag(s, new Vector3(0.6f + i * 0.4f, T, 1.05f), R(-15, 15), b =>
                        P(PrimitiveType.Cube, b, new Vector3(0, 0.16f, 0), new Vector3(0.13f, 0.12f, 0.025f), "Fried", new Vector3(0, 0, R(-8, 8))));
                Food("fries", s, new Vector3(1.75f, T, 0.75f), 1.1f);
                break;

            case "鹽酥雞":
                DeepFryer(s, new Vector3(-1.0f, T, 0.75f), 0.8f, b =>
                {
                    Scatter(b, new Vector3(0, 0.035f, 0), new Vector3(0.09f, 0.015f, 0.12f), 16, PrimitiveType.Sphere, new Vector3(0.045f, 0.035f, 0.04f), "Fried");
                    Scatter(b, new Vector3(0, 0.05f, 0), new Vector3(0.08f, 0.01f, 0.1f), 6, PrimitiveType.Cube, new Vector3(0.025f, 0.004f, 0.02f), "Veg");
                });
                // 自己挑料的食材籃
                string[] mats1 = { "Batter", "Tofu", "Veg", "Squid", "Sausage", "Corn" };
                for (int i = 0; i < 6; i++)
                {
                    var basket = G("PickBasket", s, new Vector3(0.05f + (i % 3) * 0.32f, T, 0.9f + (i / 3) * 0.3f - 0.15f));
                    P(PrimitiveType.Cube, basket, new Vector3(0, 0.03f, 0), new Vector3(0.28f, 0.06f, 0.24f), i % 2 == 0 ? "Shirt3" : "Shirt2");
                    Scatter(basket, new Vector3(0, 0.07f, 0), new Vector3(0.1f, 0.01f, 0.08f), 8, PrimitiveType.Capsule, new Vector3(0.03f, 0.04f, 0.03f), mats1[i]);
                }
                var plate = G("Serving", s, new Vector3(1.55f, T, 1.0f));
                P(PrimitiveType.Cube, plate, new Vector3(0, 0.03f, 0), new Vector3(0.18f, 0.06f, 0.14f), "Paper");
                Scatter(plate, new Vector3(0, 0.07f, 0), new Vector3(0.06f, 0.015f, 0.045f), 14, PrimitiveType.Sphere, new Vector3(0.04f, 0.03f, 0.035f), "Fried");
                for (int i = 0; i < 2; i++)
                    P(PrimitiveType.Cylinder, plate, new Vector3(-0.02f + i * 0.04f, 0.12f, 0), new Vector3(0.005f, 0.07f, 0.005f), "Bamboo", new Vector3(0, 0, 15 - i * 30));
                break;

            case "臭豆腐":
                DeepFryer(s, new Vector3(-1.0f, T, 0.75f), 0.75f, b =>
                {
                    for (int i = 0; i < 6; i++)
                        P(PrimitiveType.Cube, b, new Vector3(-0.07f + (i % 3) * 0.07f, 0.035f, -0.05f + (i / 3) * 0.1f), Vector3.one * 0.055f, "Fried", new Vector3(0, R(0, 30), 0));
                });
                var tofuPlate = G("TofuPlate", s, new Vector3(0.6f, T, 1.0f));
                P(PrimitiveType.Cylinder, tofuPlate, new Vector3(0, 0.01f, 0), new Vector3(0.3f, 0.01f, 0.3f), "PaperWhite");
                for (int i = 0; i < 4; i++)
                    P(PrimitiveType.Cube, tofuPlate, new Vector3(-0.06f + (i % 2) * 0.1f, 0.045f, -0.05f + (i / 2) * 0.1f), Vector3.one * 0.06f, "FriedDark", new Vector3(0, R(0, 30), 0));
                Scatter(tofuPlate, new Vector3(0, 0.08f, 0), new Vector3(0.08f, 0.01f, 0.08f), 14, PrimitiveType.Cube, new Vector3(0.05f, 0.006f, 0.012f), "Cabbage");   // 台式泡菜
                // 麻辣臭豆腐鍋
                var hot = StockPot(s, new Vector3(1.4f, T, 0.75f), 0.18f, 0.22f, "RedBroth");
                Scatter(hot, new Vector3(0, 0.27f, 0), new Vector3(0.1f, 0.005f, 0.1f), 6, PrimitiveType.Cube, Vector3.one * 0.05f, "Tofu");
                break;

            case "地瓜球":
                DeepFryer(s, new Vector3(-1.0f, T, 0.75f), 0.7f, b =>
                    Scatter(b, new Vector3(0, 0.035f, 0), new Vector3(0.08f, 0.01f, 0.11f), 14, PrimitiveType.Sphere, Vector3.one * 0.045f, "Fried"));
                // 用漏勺壓地瓜球（讓它膨脹變空心）
                var press = G("Press", s, new Vector3(-0.35f, T + 0.33f, 0.7f));
                P(PrimitiveType.Cylinder, press, Vector3.zero, new Vector3(0.12f, 0.005f, 0.12f), "Silver");
                P(PrimitiveType.Cylinder, press, new Vector3(0, 0.1f, -0.05f), new Vector3(0.01f, 0.1f, 0.01f), "Silver", new Vector3(-30, 0, 0));
                var doughTray = G("Dough", s, new Vector3(0.3f, T, 0.75f));
                P(PrimitiveType.Cube, doughTray, new Vector3(0, 0.02f, 0), new Vector3(0.35f, 0.04f, 0.28f), "Steel");
                Scatter(doughTray, new Vector3(0, 0.06f, 0), new Vector3(0.13f, 0.005f, 0.1f), 18, PrimitiveType.Sphere, Vector3.one * 0.035f, "Mango");
                for (int i = 0; i < 2; i++)
                    PaperBag(s, new Vector3(1.0f + i * 0.45f, T, 1.05f), R(-15, 15), b =>
                        Scatter(b, new Vector3(0, 0.16f, 0), new Vector3(0.04f, 0.02f, 0.02f), 6, PrimitiveType.Sphere, Vector3.one * 0.045f, "Fried"));
                break;

            case "大腸包小腸":
            {
                var g = CharcoalGrill(s, new Vector3(-0.9f, T, 0.75f), 1.0f);
                for (int i = 0; i < 6; i++)
                {
                    var sg = G("Sausage", g, new Vector3(-0.38f + i * 0.12f, 0.235f, 0f));
                    P(PrimitiveType.Capsule, sg, Vector3.zero, new Vector3(0.045f, 0.09f, 0.045f), "Sausage", new Vector3(90, 0, 0));
                    for (int k = 0; k < 3; k++)
                        P(PrimitiveType.Cube, sg, new Vector3(0, 0.022f, -0.05f + k * 0.05f), new Vector3(0.03f, 0.004f, 0.006f), "GrillMark");
                }
                // 糯米腸（白色、比較粗）
                for (int i = 0; i < 2; i++)
                    P(PrimitiveType.Capsule, g, new Vector3(0.38f, 0.245f, -0.08f + i * 0.16f), new Vector3(0.065f, 0.09f, 0.065f), "Rice", new Vector3(0, 0, 90));
                // 切開夾好的大腸包小腸
                for (int i = 0; i < 2; i++)
                {
                    var roll = G("RiceRoll", s, new Vector3(0.5f + i * 0.5f, T, 1.05f), 20f);
                    P(PrimitiveType.Capsule, roll, new Vector3(0, 0.035f, 0.02f), new Vector3(0.07f, 0.1f, 0.05f), "Rice", new Vector3(0, 0, 90));
                    P(PrimitiveType.Capsule, roll, new Vector3(0, 0.06f, -0.01f), new Vector3(0.04f, 0.09f, 0.04f), "Sausage", new Vector3(0, 0, 90));
                    Scatter(roll, new Vector3(0, 0.08f, 0), new Vector3(0.06f, 0.005f, 0.01f), 5, PrimitiveType.Cube, new Vector3(0.02f, 0.006f, 0.01f), "Veg");
                }
                break;
            }

            case "烤玉米":
            {
                var g = CharcoalGrill(s, new Vector3(-0.9f, T, 0.75f), 1.0f);
                for (int i = 0; i < 5; i++)
                {
                    var c = G("Corn", g, new Vector3(-0.36f + i * 0.18f, 0.25f, 0f));
                    P(PrimitiveType.Capsule, c, Vector3.zero, new Vector3(0.07f, 0.12f, 0.07f), i % 2 == 0 ? "Corn" : "CornBurnt", new Vector3(90, 0, 0));
                    P(PrimitiveType.Cylinder, c, new Vector3(0, 0, -0.17f), new Vector3(0.006f, 0.06f, 0.006f), "Bamboo", new Vector3(90, 0, 0));
                }
                // 醬料碗和刷子
                Bowl(s, new Vector3(0.1f, T, 0.75f), "BrownSauce");
                P(PrimitiveType.Cylinder, s, new Vector3(0.15f, T + 0.12f, 0.75f), new Vector3(0.012f, 0.1f, 0.012f), "Wood", new Vector3(0, 0, -25));
                for (int i = 0; i < 3; i++)
                    Food("corn", s, new Vector3(0.7f + i * 0.4f, T, 1.0f), 1.3f, 90f);
                break;
            }

            case "烤魷魚":
            {
                var g = CharcoalGrill(s, new Vector3(-0.9f, T, 0.75f), 1.0f);
                for (int i = 0; i < 3; i++) Squid(g, new Vector3(-0.3f + i * 0.3f, 0.24f, 0f));
                for (int i = 0; i < 2; i++) Squid(s, new Vector3(0.6f + i * 0.5f, T + 0.03f, 1.0f));
                Bowl(s, new Vector3(0.1f, T, 0.75f), "Sauce");
                break;
            }

            case "胡椒餅":
            {
                // 炭爐（大陶甕）放在櫃台旁邊
                var oven = G("ClayOven", s, new Vector3(-1.6f, 0f, -0.3f));
                P(PrimitiveType.Cylinder, oven, new Vector3(0, 0.5f, 0), new Vector3(0.75f, 0.5f, 0.75f), "Clay");
                P(PrimitiveType.Cylinder, oven, new Vector3(0, 1.01f, 0), new Vector3(0.6f, 0.02f, 0.6f), "CoalDark");
                P(PrimitiveType.Cylinder, oven, new Vector3(0, 1.0f, 0), new Vector3(0.5f, 0.015f, 0.5f), "Coal");
                P(PrimitiveType.Cylinder, oven, new Vector3(0, 0.25f, 0), new Vector3(0.8f, 0.03f, 0.8f), "Iron");
                PointLight(oven, new Vector3(0, 1.3f, 0), new Color(1f, 0.45f, 0.15f), 1.2f, 2f);
                Smoke(oven, new Vector3(0, 1.05f, 0), new Vector2(0.4f, 0.4f));
                // 剛出爐的胡椒餅
                var tray2 = G("BunTray", s, new Vector3(0.2f, T, 0.8f));
                P(PrimitiveType.Cube, tray2, new Vector3(0, 0.02f, 0), new Vector3(0.9f, 0.04f, 0.4f), "Steel");
                for (int i = 0; i < 8; i++)
                {
                    var bun = G("PepperBun", tray2, new Vector3(-0.33f + (i % 4) * 0.22f, 0.07f, -0.09f + (i / 4) * 0.18f));
                    P(PrimitiveType.Sphere, bun, Vector3.zero, new Vector3(0.15f, 0.07f, 0.15f), "BakedBun");
                    Scatter(bun, new Vector3(0, 0.035f, 0), new Vector3(0.04f, 0, 0.04f), 6, PrimitiveType.Sphere, Vector3.one * 0.008f, "Rice");
                }
                // 擀麵棍和生麵團
                P(PrimitiveType.Cylinder, s, new Vector3(1.2f, T + 0.03f, 0.8f), new Vector3(0.04f, 0.2f, 0.04f), "Wood", new Vector3(0, 0, 90));
                Scatter(s, new Vector3(1.4f, T + 0.04f, 1.05f), new Vector3(0.12f, 0, 0.06f), 5, PrimitiveType.Sphere, new Vector3(0.1f, 0.06f, 0.1f), "Bun");
                break;
            }

            case "蚵仔煎":
            {
                var g = Griddle(s, new Vector3(-0.8f, T, 0.75f), 1.1f, 0.45f);
                for (int i = 0; i < 3; i++) OysterOmelette(g, new Vector3(-0.32f + i * 0.3f, 0.145f, 0.02f));
                var oysters = G("Oysters", s, new Vector3(0.3f, T, 0.75f));
                P(PrimitiveType.Cylinder, oysters, new Vector3(0, 0.04f, 0), new Vector3(0.25f, 0.04f, 0.25f), "Steel");
                Scatter(oysters, new Vector3(0, 0.085f, 0), new Vector3(0.08f, 0.01f, 0.08f), 14, PrimitiveType.Sphere, new Vector3(0.04f, 0.015f, 0.03f), "Oyster");
                var plated = G("Plated", s, new Vector3(1.1f, T, 1.0f));
                P(PrimitiveType.Cylinder, plated, new Vector3(0, 0.01f, 0), new Vector3(0.3f, 0.01f, 0.3f), "PaperWhite");
                OysterOmelette(plated, new Vector3(0, 0.02f, 0));
                break;
            }

            case "炸彈蔥油餅":
            {
                var g = Griddle(s, new Vector3(-0.8f, T, 0.75f), 1.1f, 0.45f);
                for (int i = 0; i < 3; i++)
                {
                    var pc = G("Pancake", g, new Vector3(-0.32f + i * 0.3f, 0.15f, 0.02f));
                    P(PrimitiveType.Cylinder, pc, Vector3.zero, new Vector3(0.22f, 0.012f, 0.22f), i == 1 ? "Batter" : "Fried");
                    Scatter(pc, new Vector3(0, 0.014f, 0), new Vector3(0.07f, 0, 0.07f), 8, PrimitiveType.Cube, new Vector3(0.012f, 0.004f, 0.012f), "Veg");
                }
                // 炸彈蛋：煎到半熟的荷包蛋
                for (int i = 0; i < 2; i++) FriedEgg(g, new Vector3(0.38f, 0.15f, -0.1f + i * 0.2f));
                var dough = G("DoughBalls", s, new Vector3(0.3f, T, 0.75f));
                Scatter(dough, new Vector3(0, 0.04f, 0), new Vector3(0.12f, 0, 0.08f), 6, PrimitiveType.Sphere, new Vector3(0.1f, 0.07f, 0.1f), "Bun");
                for (int i = 0; i < 2; i++)
                    PaperBag(s, new Vector3(1.0f + i * 0.45f, T, 1.05f), R(-15, 15), b =>
                        P(PrimitiveType.Cylinder, b, new Vector3(0, 0.16f, 0), new Vector3(0.13f, 0.01f, 0.13f), "Fried", new Vector3(90, 0, 0)));
                break;
            }

            case "夜市牛排":
            {
                var g = Griddle(s, new Vector3(-0.9f, T, 0.75f), 1.0f, 0.45f);
                for (int i = 0; i < 2; i++)
                    P(PrimitiveType.Cube, g, new Vector3(-0.25f + i * 0.25f, 0.16f, 0), new Vector3(0.16f, 0.03f, 0.12f), "Steak", new Vector3(0, R(-20, 20), 0));
                FriedEgg(g, new Vector3(0.3f, 0.15f, 0));
                // 鐵盤牛排：木墊上的黑鐵盤，有牛排、蛋、麵、黑胡椒醬
                for (int i = 0; i < 2; i++)
                {
                    var sizzle = G("SizzlingPlate", s, new Vector3(0.45f + i * 0.75f, T, 1.0f), 10f);
                    P(PrimitiveType.Cube, sizzle, new Vector3(0, 0.01f, 0), new Vector3(0.38f, 0.02f, 0.28f), "Wood");
                    P(PrimitiveType.Cylinder, sizzle, new Vector3(0, 0.03f, 0), new Vector3(0.34f, 0.012f, 0.24f), "Iron");
                    P(PrimitiveType.Cube, sizzle, new Vector3(-0.05f, 0.055f, 0), new Vector3(0.14f, 0.025f, 0.1f), "Steak");
                    P(PrimitiveType.Cylinder, sizzle, new Vector3(-0.05f, 0.07f, 0), new Vector3(0.1f, 0.004f, 0.07f), "BrownSauce");
                    Scatter(sizzle, new Vector3(0.09f, 0.05f, 0.03f), new Vector3(0.04f, 0.01f, 0.03f), 12, PrimitiveType.Cylinder, new Vector3(0.006f, 0.04f, 0.006f), "Noodle");
                    FriedEgg(sizzle, new Vector3(0.09f, 0.045f, -0.06f), 0.7f);
                    Steam(sizzle, new Vector3(0, 0.08f, 0), new Vector2(0.25f, 0.15f));
                }
                break;
            }

            case "生煎包":
            {
                // 大圓鐵鍋，一圈一圈排滿生煎包，旁邊放鍋蓋
                var pan = G("BigPan", s, new Vector3(-0.8f, T, 0.75f));
                P(PrimitiveType.Cylinder, pan, new Vector3(0, 0.05f, 0), new Vector3(0.7f, 0.05f, 0.7f), "Iron");
                P(PrimitiveType.Cylinder, pan, new Vector3(0, 0.1f, 0), new Vector3(0.66f, 0.005f, 0.66f), "Oil");
                for (int ring = 0; ring < 2; ring++)
                {
                    int n = ring == 0 ? 6 : 12;
                    float rad = ring == 0 ? 0.11f : 0.24f;
                    for (int i = 0; i < n; i++)
                    {
                        float a = i * Mathf.PI * 2f / n;
                        var bun = G("Bun", pan, new Vector3(Mathf.Cos(a) * rad, 0.13f, Mathf.Sin(a) * rad));
                        P(PrimitiveType.Sphere, bun, Vector3.zero, new Vector3(0.085f, 0.06f, 0.085f), "Bun");
                        Scatter(bun, new Vector3(0, 0.03f, 0), new Vector3(0.015f, 0, 0.015f), 3, PrimitiveType.Sphere, Vector3.one * 0.006f, "Black");
                    }
                }
                P(PrimitiveType.Sphere, s, new Vector3(-0.2f, T + 0.2f, 0.6f), new Vector3(0.6f, 0.25f, 0.06f), "Steel", new Vector3(-70, 0, 0));
                Steam(pan, new Vector3(0, 0.15f, 0), new Vector2(0.5f, 0.5f));
                var box = G("TakeAway", s, new Vector3(0.9f, T, 1.0f));
                P(PrimitiveType.Cube, box, new Vector3(0, 0.02f, 0), new Vector3(0.25f, 0.04f, 0.18f), "PaperWhite");
                for (int i = 0; i < 4; i++)
                    P(PrimitiveType.Sphere, box, new Vector3(-0.06f + (i % 2) * 0.12f, 0.06f, -0.04f + (i / 2) * 0.08f), new Vector3(0.08f, 0.055f, 0.08f), "Bun");
                break;
            }

            case "刈包":
            {
                // 蒸籠、滷肉鍋、做好的刈包
                Food("steamer", s, new Vector3(-1.3f, T, 0.75f), 1.0f);
                Steam(s, new Vector3(-1.3f, T + 0.6f, 0.75f), new Vector2(0.3f, 0.3f));
                var pot = StockPot(s, new Vector3(-0.5f, T, 0.75f), 0.18f, 0.2f, "Broth");
                Scatter(pot, new Vector3(0, 0.255f, 0), new Vector3(0.09f, 0.003f, 0.09f), 8, PrimitiveType.Cube, new Vector3(0.05f, 0.02f, 0.035f), "Pork");
                for (int i = 0; i < 4; i++) GuaBao(s, new Vector3(0.3f + i * 0.4f, T, 1.0f));
                break;
            }

            case "藥燉排骨":
            {
                var pot = StockPot(s, new Vector3(-0.9f, T, 0.75f), 0.3f, 0.35f, "HerbalBroth");
                Scatter(pot, new Vector3(0, 0.405f, 0), new Vector3(0.18f, 0.003f, 0.18f), 10, PrimitiveType.Capsule, new Vector3(0.035f, 0.05f, 0.035f), "Pork");
                Scatter(pot, new Vector3(0, 0.41f, 0), new Vector3(0.18f, 0.003f, 0.18f), 6, PrimitiveType.Cube, new Vector3(0.05f, 0.005f, 0.01f), "Peanut");   // 中藥材
                for (int i = 0; i < 4; i++)
                {
                    var b = G("ClayBowl", s, new Vector3(0.1f + i * 0.4f, T, 1.0f));
                    P(PrimitiveType.Cylinder, b, new Vector3(0, 0.05f, 0), new Vector3(0.18f, 0.05f, 0.18f), "Clay");
                    P(PrimitiveType.Cylinder, b, new Vector3(0, 0.1f, 0), new Vector3(0.16f, 0.003f, 0.16f), "HerbalBroth");
                    P(PrimitiveType.Capsule, b, new Vector3(0.02f, 0.11f, 0), new Vector3(0.03f, 0.045f, 0.03f), "Pork", new Vector3(0, 0, 80));
                }
                break;
            }

            case "大腸麵線":
            {
                var pot = StockPot(s, new Vector3(-0.9f, T, 0.75f), 0.3f, 0.32f, "Broth");
                Scatter(pot, new Vector3(0, 0.375f, 0), new Vector3(0.2f, 0.003f, 0.2f), 20, PrimitiveType.Cylinder, new Vector3(0.005f, 0.05f, 0.005f), "Noodle");
                Scatter(pot, new Vector3(0, 0.38f, 0), new Vector3(0.18f, 0.003f, 0.18f), 6, PrimitiveType.Capsule, new Vector3(0.03f, 0.03f, 0.03f), "Pork");
                for (int i = 0; i < 4; i++)
                {
                    var b = G("NoodleBowl", s, new Vector3(0.1f + i * 0.4f, T, 1.0f));
                    Bowl(b, Vector3.zero, "Broth");
                    Scatter(b, new Vector3(0, 0.075f, 0), new Vector3(0.04f, 0.002f, 0.04f), 5, PrimitiveType.Cube, new Vector3(0.015f, 0.003f, 0.015f), "Veg");
                }
                break;
            }

            case "滷味":
            {
                // 一籃一籃自己挑的滷味食材
                string[] items = { "Tofu", "Veg", "Sausage", "Noodle", "Rice", "Pork" };
                for (int i = 0; i < 6; i++)
                {
                    var basket = G("LuWeiBasket", s, new Vector3(-1.5f + (i % 3) * 0.35f, T, 0.65f + (i / 3) * 0.3f));
                    P(PrimitiveType.Cube, basket, new Vector3(0, 0.03f, 0), new Vector3(0.3f, 0.06f, 0.25f), i % 2 == 0 ? "Shirt4" : "Shirt2");
                    Scatter(basket, new Vector3(0, 0.075f, 0), new Vector3(0.1f, 0.01f, 0.08f), 8,
                        i == 4 ? PrimitiveType.Sphere : PrimitiveType.Cube, new Vector3(0.04f, 0.03f, 0.04f), items[i]);
                }
                var pot = StockPot(s, new Vector3(0.4f, T, 0.75f), 0.25f, 0.3f, "HerbalBroth");
                Scatter(pot, new Vector3(0, 0.355f, 0), new Vector3(0.15f, 0.003f, 0.15f), 8, PrimitiveType.Cube, Vector3.one * 0.04f, "Tofu");
                Bowl(s, new Vector3(1.3f, T, 1.0f), "HerbalBroth", 1.3f);
                break;
            }

            case "珍珠奶茶":
            {
                // 茶桶、雪克杯、封口機、做好的飲料
                for (int i = 0; i < 2; i++)
                {
                    var urn = G("TeaUrn", s, new Vector3(-1.6f + i * 0.35f, T, 0.65f));
                    P(PrimitiveType.Cylinder, urn, new Vector3(0, 0.2f, 0), new Vector3(0.25f, 0.2f, 0.25f), "Steel");
                    P(PrimitiveType.Cube, urn, new Vector3(0, 0.08f, 0.14f), new Vector3(0.03f, 0.03f, 0.06f), "Black");
                }
                for (int i = 0; i < 3; i++)
                {
                    var sh = G("Shaker", s, new Vector3(-0.8f + i * 0.13f, T, 0.75f));
                    P(PrimitiveType.Cylinder, sh, new Vector3(0, 0.1f, 0), new Vector3(0.09f, 0.1f, 0.09f), "Cup");
                    P(PrimitiveType.Cylinder, sh, new Vector3(0, 0.22f, 0), new Vector3(0.095f, 0.025f, 0.095f), "Silver");
                }
                Sealer(s, new Vector3(-0.15f, T, 0.7f));
                var pearlPot = G("PearlPot", s, new Vector3(0.35f, T, 0.7f));
                P(PrimitiveType.Cylinder, pearlPot, new Vector3(0, 0.1f, 0), new Vector3(0.25f, 0.1f, 0.25f), "Steel");
                Scatter(pearlPot, new Vector3(0, 0.205f, 0), new Vector3(0.08f, 0.005f, 0.08f), 30, PrimitiveType.Sphere, Vector3.one * 0.025f, "Pearl");
                string[] drinks = { "MilkTea", "MilkTea", "PapayaMilk", "WinterMelon", "MilkTea" };
                for (int i = 0; i < 5; i++) DrinkCup(s, new Vector3(0.75f + i * 0.26f, T, 1.05f), drinks[i], drinks[i] == "MilkTea");
                break;
            }

            case "檸檬愛玉":
            {
                // 愛玉大玻璃罐、檸檬、甘蔗、榨汁機
                var jar = G("JellyJar", s, new Vector3(-1.4f, T, 0.7f));
                P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.15f, 0), new Vector3(0.28f, 0.15f, 0.28f), "LemonDrink");
                Scatter(jar, new Vector3(0, 0.15f, 0), new Vector3(0.09f, 0.12f, 0.09f), 20, PrimitiveType.Cube, Vector3.one * 0.03f, "Jelly");
                P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.16f, 0), new Vector3(0.3f, 0.16f, 0.3f), "Cup");
                Scatter(s, new Vector3(-0.85f, T + 0.04f, 0.75f), new Vector3(0.12f, 0, 0.1f), 8, PrimitiveType.Sphere, new Vector3(0.07f, 0.06f, 0.06f), "Lemon");
                // 甘蔗靠在牆邊
                for (int i = 0; i < 5; i++)
                {
                    var cane = G("Sugarcane", s, new Vector3(1.8f + i * 0.06f, 0f, -1.2f), 0f);
                    for (int k = 0; k < 6; k++)
                        P(PrimitiveType.Cylinder, cane, new Vector3(0, 0.12f + k * 0.25f, 0), new Vector3(0.05f, 0.12f, 0.05f), k % 2 == 0 ? "Sugarcane" : "Rind", new Vector3(0, 0, 4));
                }
                var juicer = G("Juicer", s, new Vector3(-0.3f, T, 0.7f));
                P(PrimitiveType.Cube, juicer, new Vector3(0, 0.15f, 0), new Vector3(0.3f, 0.3f, 0.25f), "Steel");
                for (int i = 0; i < 2; i++)
                    P(PrimitiveType.Cylinder, juicer, new Vector3(0, 0.2f, 0.13f), new Vector3(0.08f, 0.01f, 0.08f), "Silver", new Vector3(90, 0, 0));
                for (int i = 0; i < 4; i++) DrinkCup(s, new Vector3(0.4f + i * 0.28f, T, 1.05f), i < 2 ? "LemonDrink" : "Sugarcane", false, i < 2 ? "jelly" : null);
                break;
            }

            case "豆花冰品":
            {
                // 剉冰機：轉盤、冰塊、下面的冰碗
                var shaver = G("IceShaver", s, new Vector3(-1.3f, T, 0.7f));
                P(PrimitiveType.Cube, shaver, new Vector3(0, 0.03f, 0), new Vector3(0.4f, 0.06f, 0.35f), "Shirt2");
                P(PrimitiveType.Cube, shaver, new Vector3(0, 0.3f, -0.14f), new Vector3(0.08f, 0.55f, 0.08f), "Shirt2");
                P(PrimitiveType.Cube, shaver, new Vector3(0, 0.55f, 0f), new Vector3(0.32f, 0.08f, 0.3f), "Shirt2");
                P(PrimitiveType.Cube, shaver, new Vector3(0, 0.44f, 0f), new Vector3(0.18f, 0.14f, 0.18f), "Ice");
                P(PrimitiveType.Cylinder, shaver, new Vector3(0, 0.62f, 0), new Vector3(0.22f, 0.02f, 0.22f), "Silver");
                P(PrimitiveType.Cylinder, shaver, new Vector3(0.1f, 0.68f, 0), new Vector3(0.02f, 0.05f, 0.02f), "Black");
                var iceBowl = G("IceBowl", shaver, new Vector3(0, 0.06f, 0.02f));
                Bowl(iceBowl, Vector3.zero, "Snow");
                P(PrimitiveType.Sphere, iceBowl, new Vector3(0, 0.08f, 0), new Vector3(0.14f, 0.1f, 0.14f), "Snow");
                // 豆花木桶
                Food("barrel", s, new Vector3(-0.5f, T, 0.75f), 0.6f);
                P(PrimitiveType.Cylinder, s, new Vector3(-0.5f, T + 0.41f, 0.75f), new Vector3(0.38f, 0.003f, 0.38f), "Douhua");
                // 芒果冰和豆花成品
                for (int i = 0; i < 2; i++) MangoIce(s, new Vector3(0.3f + i * 0.4f, T, 1.0f));
                for (int i = 0; i < 2; i++)
                {
                    var b = G("Douhua", s, new Vector3(1.2f + i * 0.35f, T, 1.0f));
                    Bowl(b, Vector3.zero, "Douhua");
                    Scatter(b, new Vector3(0, 0.075f, 0), new Vector3(0.04f, 0.002f, 0.04f), 10, PrimitiveType.Sphere, Vector3.one * 0.014f, "Peanut");
                }
                break;
            }

            case "雞蛋糕":
            {
                // 雞蛋糕模具（上下兩片鐵模，上片打開）
                var mold = G("EggCakeMold", s, new Vector3(-1.2f, T, 0.7f));
                P(PrimitiveType.Cube, mold, new Vector3(0, 0.05f, 0), new Vector3(0.45f, 0.1f, 0.35f), "Steel");
                P(PrimitiveType.Cube, mold, new Vector3(0, 0.11f, 0), new Vector3(0.4f, 0.02f, 0.3f), "Iron");
                for (int i = 0; i < 12; i++)
                    P(PrimitiveType.Sphere, mold, new Vector3(-0.15f + (i % 4) * 0.1f, 0.125f, -0.09f + (i / 4) * 0.09f), Vector3.one * 0.06f, "Fried");
                P(PrimitiveType.Cube, mold, new Vector3(0, 0.25f, -0.2f), new Vector3(0.4f, 0.02f, 0.3f), "Iron", new Vector3(-70, 0, 0));
                P(PrimitiveType.Cylinder, mold, new Vector3(0.28f, 0.12f, 0), new Vector3(0.02f, 0.08f, 0.02f), "Wood", new Vector3(0, 0, 90));
                // 車輪餅模具
                var wheel = G("WheelCakeMold", s, new Vector3(-0.4f, T, 0.7f));
                P(PrimitiveType.Cube, wheel, new Vector3(0, 0.05f, 0), new Vector3(0.5f, 0.1f, 0.35f), "Steel");
                for (int i = 0; i < 6; i++)
                {
                    var pos = new Vector3(-0.15f + (i % 3) * 0.15f, 0.105f, -0.08f + (i / 3) * 0.16f);
                    P(PrimitiveType.Cylinder, wheel, pos, new Vector3(0.12f, 0.01f, 0.12f), "Iron");
                    P(PrimitiveType.Cylinder, wheel, pos + new Vector3(0, 0.012f, 0), new Vector3(0.1f, 0.012f, 0.1f), i % 2 == 0 ? "Fried" : "Batter");
                }
                // 成品：紙袋裝的雞蛋糕、疊起來的車輪餅
                for (int i = 0; i < 2; i++)
                    PaperBag(s, new Vector3(0.45f + i * 0.4f, T, 1.05f), R(-15, 15), b =>
                        Scatter(b, new Vector3(0, 0.16f, 0), new Vector3(0.04f, 0.02f, 0.02f), 7, PrimitiveType.Sphere, Vector3.one * 0.05f, "Fried"));
                for (int i = 0; i < 4; i++)
                    P(PrimitiveType.Cylinder, s, new Vector3(1.5f, T + 0.02f + i * 0.035f, 1.0f), new Vector3(0.11f, 0.016f, 0.11f), "Fried");
                break;
            }

            case "章魚燒":
            {
                // 章魚燒鐵板：一格一格半圓形的洞
                var pan = G("TakoyakiPan", s, new Vector3(-0.9f, T, 0.72f));
                P(PrimitiveType.Cube, pan, new Vector3(0, 0.06f, 0), new Vector3(0.7f, 0.12f, 0.42f), "Steel");
                P(PrimitiveType.Cube, pan, new Vector3(0, 0.13f, 0), new Vector3(0.62f, 0.03f, 0.36f), "Iron");
                for (int i = 0; i < 24; i++)
                {
                    var pos = new Vector3(-0.25f + (i % 6) * 0.1f, 0.15f, -0.13f + (i / 6) * 0.087f);
                    P(PrimitiveType.Sphere, pan, pos, Vector3.one * 0.07f, i % 5 == 0 ? "Batter" : "Fried");
                }
                // 竹籤
                for (int i = 0; i < 2; i++)
                    P(PrimitiveType.Cylinder, s, new Vector3(-0.45f, T + 0.2f, 0.6f + i * 0.04f), new Vector3(0.006f, 0.1f, 0.006f), "Bamboo", new Vector3(0, 0, -40));
                for (int i = 0; i < 3; i++) TakoyakiBoat(s, new Vector3(0.2f + i * 0.45f, T, 1.0f));
                break;
            }

            case "可麗餅":
            {
                // 圓形可麗餅鐵板、T 字刮板、可麗餅架
                var g = G("CrepeGriddle", s, new Vector3(-1.1f, T, 0.72f));
                P(PrimitiveType.Cylinder, g, new Vector3(0, 0.05f, 0), new Vector3(0.48f, 0.05f, 0.48f), "Steel");
                P(PrimitiveType.Cylinder, g, new Vector3(0, 0.105f, 0), new Vector3(0.44f, 0.008f, 0.44f), "Iron");
                P(PrimitiveType.Cylinder, g, new Vector3(0, 0.113f, 0), new Vector3(0.4f, 0.003f, 0.4f), "Fried");
                var t = G("Spreader", g, new Vector3(0.1f, 0.13f, 0), 30f);
                P(PrimitiveType.Cube, t, Vector3.zero, new Vector3(0.16f, 0.015f, 0.015f), "Wood");
                P(PrimitiveType.Cylinder, t, new Vector3(0, 0, -0.06f), new Vector3(0.012f, 0.06f, 0.012f), "Wood", new Vector3(90, 0, 0));
                var stand = G("CrepeStand", s, new Vector3(0.4f, T, 0.9f));
                P(PrimitiveType.Cube, stand, new Vector3(0, 0.12f, 0), new Vector3(0.8f, 0.03f, 0.18f), "Wood");
                foreach (var x in new[] { -0.38f, 0.38f })
                    P(PrimitiveType.Cube, stand, new Vector3(x, 0.06f, 0), new Vector3(0.03f, 0.12f, 0.18f), "Wood");
                for (int i = 0; i < 4; i++) Crepe(stand, new Vector3(-0.27f + i * 0.18f, 0.06f, 0), i % 2 == 0);
                Scatter(s, new Vector3(1.4f, T + 0.04f, 0.75f), new Vector3(0.1f, 0, 0.08f), 8, PrimitiveType.Sphere, new Vector3(0.05f, 0.06f, 0.05f), "Strawberry");
                break;
            }

            case "糖葫蘆":
            {
                // 保麗龍架插滿糖葫蘆、熬糖鍋、棉花糖機
                var foam = G("SkewerStand", s, new Vector3(-0.9f, T, 0.8f));
                P(PrimitiveType.Cube, foam, new Vector3(0, 0.1f, 0), new Vector3(0.7f, 0.2f, 0.25f), "PaperWhite");
                for (int i = 0; i < 10; i++)
                {
                    var stick = G("Tanghulu", foam, new Vector3(-0.3f + (i % 5) * 0.15f, 0.2f, -0.06f + (i / 5) * 0.12f));
                    P(PrimitiveType.Cylinder, stick, new Vector3(0, 0.2f, 0), new Vector3(0.008f, 0.2f, 0.008f), "Bamboo");
                    for (int k = 0; k < 4; k++)
                        P(PrimitiveType.Sphere, stick, new Vector3(0, 0.14f + k * 0.065f, 0), new Vector3(0.06f, 0.065f, 0.06f), i % 3 == 2 ? "Veg" : "Strawberry");
                }
                var sugar = StockPot(s, new Vector3(0.1f, T, 0.75f), 0.14f, 0.12f, "Caramel");
                var candy = G("CottonCandy", s, new Vector3(0.9f, T, 0.75f));
                P(PrimitiveType.Cylinder, candy, new Vector3(0, 0.1f, 0), new Vector3(0.45f, 0.1f, 0.45f), "Steel");
                P(PrimitiveType.Sphere, candy, new Vector3(0, 0.22f, 0), new Vector3(0.3f, 0.15f, 0.3f), "Pink");
                for (int i = 0; i < 2; i++)
                {
                    var cc = G("CottonOnStick", s, new Vector3(1.45f + i * 0.25f, T, 1.0f));
                    P(PrimitiveType.Cylinder, cc, new Vector3(0, 0.12f, 0), new Vector3(0.01f, 0.12f, 0.01f), "Bamboo");
                    P(PrimitiveType.Sphere, cc, new Vector3(0, 0.3f, 0), new Vector3(0.2f, 0.22f, 0.2f), i == 0 ? "Pink" : "Shirt1");
                }
                break;
            }

            case "水果切盤":
            {
                // 冰櫃裡擺著切好的水果
                var gc = GlassCase(s, new Vector3(-0.6f, T, 0.85f), new Vector3(1.4f, 0.35f, 0.5f));
                P(PrimitiveType.Cube, gc, new Vector3(0, 0.06f, 0), new Vector3(1.35f, 0.04f, 0.45f), "Snow");
                for (int i = 0; i < 6; i++)
                {
                    var fruitTray = G("FruitTray", gc, new Vector3(-0.5f + i * 0.2f, 0.08f, 0));
                    P(PrimitiveType.Cube, fruitTray, new Vector3(0, 0.01f, 0), new Vector3(0.17f, 0.02f, 0.35f), "PaperWhite");
                    switch (i % 3)
                    {
                        case 0:   // 西瓜：紅肉綠皮
                            for (int k = 0; k < 4; k++)
                            {
                                P(PrimitiveType.Cube, fruitTray, new Vector3(0, 0.05f, -0.12f + k * 0.08f), new Vector3(0.12f, 0.06f, 0.05f), "Watermelon");
                                P(PrimitiveType.Cube, fruitTray, new Vector3(0, 0.015f, -0.12f + k * 0.08f), new Vector3(0.12f, 0.015f, 0.05f), "Rind");
                            }
                            break;
                        case 1:
                            Scatter(fruitTray, new Vector3(0, 0.04f, 0), new Vector3(0.05f, 0.01f, 0.14f), 12, PrimitiveType.Cube, Vector3.one * 0.035f, "Pineapple");
                            break;
                        default:
                            Scatter(fruitTray, new Vector3(0, 0.04f, 0), new Vector3(0.05f, 0.01f, 0.14f), 12, PrimitiveType.Cube, Vector3.one * 0.035f, "Guava");
                            break;
                    }
                }
                Food("watermelon", s, new Vector3(0.6f, T, 0.75f), 0.8f);
                Food("pineapple", s, new Vector3(1.0f, T, 0.75f), 0.9f);
                // 外帶盒
                for (int i = 0; i < 3; i++)
                {
                    var box = G("FruitBox", s, new Vector3(0.5f + i * 0.4f, T, 1.12f));
                    P(PrimitiveType.Cube, box, new Vector3(0, 0.03f, 0), new Vector3(0.2f, 0.06f, 0.14f), "Cup");
                    Scatter(box, new Vector3(0, 0.03f, 0), new Vector3(0.07f, 0.01f, 0.04f), 8, PrimitiveType.Cube, Vector3.one * 0.03f,
                        new[] { "Watermelon", "Pineapple", "Guava" }[i]);
                }
                break;
            }

            case "鹹水雞":
            {
                var gc = GlassCase(s, new Vector3(-0.7f, T, 0.85f), new Vector3(1.3f, 0.35f, 0.5f));
                string[] fills = { "Chicken", "Veg", "Corn", "Tofu" };
                for (int i = 0; i < 4; i++)
                {
                    var fillTray = G("Tray", gc, new Vector3(-0.45f + i * 0.3f, 0.04f, 0));
                    P(PrimitiveType.Cube, fillTray, new Vector3(0, 0.02f, 0), new Vector3(0.26f, 0.04f, 0.38f), "Steel");
                    Scatter(fillTray, new Vector3(0, 0.06f, 0), new Vector3(0.09f, 0.015f, 0.14f), 10,
                        i == 1 ? PrimitiveType.Capsule : PrimitiveType.Cube, new Vector3(0.05f, 0.04f, 0.04f), fills[i]);
                }
                Food("broccoli", s, new Vector3(0.4f, T, 0.75f), 1.2f);
                var mix = G("MixBowl", s, new Vector3(1.0f, T, 0.95f));
                P(PrimitiveType.Sphere, mix, new Vector3(0, 0.06f, 0), new Vector3(0.35f, 0.15f, 0.35f), "Silver");
                Scatter(mix, new Vector3(0, 0.12f, 0), new Vector3(0.1f, 0.01f, 0.1f), 12, PrimitiveType.Cube, Vector3.one * 0.035f, "Chicken");
                Scatter(mix, new Vector3(0, 0.13f, 0), new Vector3(0.1f, 0.01f, 0.1f), 6, PrimitiveType.Cube, new Vector3(0.03f, 0.01f, 0.01f), "Sauce");
                break;
            }

            case "潤餅捲":
            {
                // 一疊薄餅皮、各種餡料、捲好的潤餅
                var wraps = G("Wrappers", s, new Vector3(-1.4f, T, 0.75f));
                for (int i = 0; i < 8; i++)
                    P(PrimitiveType.Cylinder, wraps, new Vector3(R(-0.01f, 0.01f), 0.004f + i * 0.004f, R(-0.01f, 0.01f)), new Vector3(0.32f, 0.002f, 0.32f), "Bun");
                string[] fills = { "Cabbage", "Peanut", "Egg", "Pork", "Veg" };
                for (int i = 0; i < 5; i++)
                {
                    var fillTray = G("FillingTray", s, new Vector3(-0.9f + i * 0.3f, T, 0.7f));
                    P(PrimitiveType.Cube, fillTray, new Vector3(0, 0.025f, 0), new Vector3(0.26f, 0.05f, 0.22f), "Steel");
                    if (fills[i] == "Peanut")
                        P(PrimitiveType.Cube, fillTray, new Vector3(0, 0.05f, 0), new Vector3(0.22f, 0.01f, 0.18f), "Peanut");
                    else
                        Scatter(fillTray, new Vector3(0, 0.06f, 0), new Vector3(0.09f, 0.01f, 0.07f), 14, PrimitiveType.Cube, new Vector3(0.05f, 0.006f, 0.012f), fills[i]);
                }
                // 攤開正在捲的那一張
                var open = G("OpenWrap", s, new Vector3(0.75f, T, 0.75f));
                P(PrimitiveType.Cylinder, open, new Vector3(0, 0.004f, 0), new Vector3(0.32f, 0.002f, 0.32f), "Bun");
                Scatter(open, new Vector3(0, 0.015f, 0), new Vector3(0.08f, 0.005f, 0.03f), 12, PrimitiveType.Cube, new Vector3(0.04f, 0.006f, 0.01f), "Cabbage");
                for (int i = 0; i < 3; i++)
                {
                    var roll = G("SpringRoll", s, new Vector3(1.3f + (i % 2) * 0.15f, T + 0.04f + (i / 2) * 0.07f, 1.0f));
                    P(PrimitiveType.Capsule, roll, Vector3.zero, new Vector3(0.07f, 0.12f, 0.07f), "Bun", new Vector3(0, 0, 90));
                    P(PrimitiveType.Cylinder, roll, new Vector3(0.12f, 0, 0), new Vector3(0.06f, 0.002f, 0.06f), "Cabbage", new Vector3(0, 0, 90));
                }
                break;
            }

            default:
                if (BuildStreetBFood(s, info)) break;
                for (int i = 0; i < info.props.Length; i++)
                    Food(info.props[i], s, new Vector3(-1.3f + i * 1.3f, T, 0.9f), 1.1f, R(-30f, 30f));
                break;
        }
    }

    // ---------- 食物小零件 ----------

    static void Squid(Transform parent, Vector3 pos)
    {
        var q = G("Squid", parent, pos, R(-10, 10));
        P(PrimitiveType.Sphere, q, Vector3.zero, new Vector3(0.09f, 0.035f, 0.26f), "Squid");
        P(PrimitiveType.Cube, q, new Vector3(0, 0, 0.12f), new Vector3(0.14f, 0.01f, 0.06f), "Squid", new Vector3(0, 45, 0));
        for (int i = 0; i < 6; i++)
            P(PrimitiveType.Cube, q, new Vector3(-0.04f + i * 0.016f, 0, -0.18f), new Vector3(0.01f, 0.01f, 0.1f), "Squid", new Vector3(0, R(-15, 15), 0));
        P(PrimitiveType.Cylinder, q, new Vector3(0, 0, -0.05f), new Vector3(0.008f, 0.22f, 0.008f), "Bamboo", new Vector3(90, 0, 0));
        for (int i = 0; i < 3; i++)
            P(PrimitiveType.Cube, q, new Vector3(0, 0.018f, -0.06f + i * 0.06f), new Vector3(0.07f, 0.003f, 0.006f), "GrillMark");
    }

    static void OysterOmelette(Transform parent, Vector3 pos)
    {
        var o = G("OysterOmelette", parent, pos);
        P(PrimitiveType.Cylinder, o, new Vector3(0, 0.005f, 0), new Vector3(0.22f, 0.006f, 0.22f), "Starch");
        P(PrimitiveType.Cylinder, o, new Vector3(0, 0.008f, 0), new Vector3(0.18f, 0.006f, 0.18f), "Egg");
        Scatter(o, new Vector3(0, 0.015f, 0), new Vector3(0.06f, 0.002f, 0.06f), 6, PrimitiveType.Sphere, new Vector3(0.035f, 0.012f, 0.025f), "Oyster");
        Scatter(o, new Vector3(0, 0.016f, 0), new Vector3(0.06f, 0.001f, 0.06f), 6, PrimitiveType.Cube, new Vector3(0.03f, 0.004f, 0.012f), "Veg");
        P(PrimitiveType.Cylinder, o, new Vector3(0, 0.017f, 0), new Vector3(0.1f, 0.003f, 0.1f), "Sauce");
    }

    static void FriedEgg(Transform parent, Vector3 pos, float size = 1f)
    {
        var e = G("FriedEgg", parent, pos);
        P(PrimitiveType.Cylinder, e, new Vector3(0, 0.003f, 0), new Vector3(0.12f, 0.004f, 0.11f) * size, "EggWhite");
        P(PrimitiveType.Sphere, e, new Vector3(0.01f, 0.01f, 0), new Vector3(0.045f, 0.025f, 0.045f) * size, "Egg");
    }

    static void GuaBao(Transform parent, Vector3 pos)
    {
        var g = G("GuaBao", parent, pos, R(-20, 20));
        P(PrimitiveType.Sphere, g, new Vector3(0, 0.03f, -0.02f), new Vector3(0.16f, 0.04f, 0.1f), "Bun", new Vector3(-15, 0, 0));
        P(PrimitiveType.Cube, g, new Vector3(0, 0.06f, 0.0f), new Vector3(0.12f, 0.025f, 0.05f), "Pork", new Vector3(-30, 0, 0));
        Scatter(g, new Vector3(0, 0.075f, 0.01f), new Vector3(0.04f, 0.005f, 0.01f), 6, PrimitiveType.Cube, new Vector3(0.015f, 0.004f, 0.012f), "Veg");
        Scatter(g, new Vector3(0, 0.078f, 0.0f), new Vector3(0.04f, 0.003f, 0.01f), 8, PrimitiveType.Cube, Vector3.one * 0.008f, "Peanut");
        P(PrimitiveType.Sphere, g, new Vector3(0, 0.07f, 0.03f), new Vector3(0.16f, 0.04f, 0.1f), "Bun", new Vector3(30, 0, 0));
    }

    static void MangoIce(Transform parent, Vector3 pos)
    {
        var m = G("MangoIce", parent, pos);
        Bowl(m, Vector3.zero, "Snow", 1.3f);
        P(PrimitiveType.Sphere, m, new Vector3(0, 0.1f, 0), new Vector3(0.18f, 0.12f, 0.18f), "Snow");
        Scatter(m, new Vector3(0, 0.15f, 0), new Vector3(0.06f, 0.02f, 0.06f), 12, PrimitiveType.Cube, Vector3.one * 0.035f, "Mango");
        P(PrimitiveType.Sphere, m, new Vector3(0, 0.19f, 0), Vector3.one * 0.06f, "Mayo");   // 煉乳／冰淇淋
    }

    static void TakoyakiBoat(Transform parent, Vector3 pos)
    {
        var b = G("TakoyakiBoat", parent, pos, R(-15, 15));
        P(PrimitiveType.Cube, b, new Vector3(0, 0.015f, 0), new Vector3(0.24f, 0.03f, 0.12f), "Paper");
        for (int i = 0; i < 6; i++)
            P(PrimitiveType.Sphere, b, new Vector3(-0.075f + (i % 3) * 0.075f, 0.055f, -0.03f + (i / 3) * 0.06f), Vector3.one * 0.06f, "Fried");
        for (int i = 0; i < 6; i++)
            P(PrimitiveType.Sphere, b, new Vector3(-0.075f + (i % 3) * 0.075f, 0.08f, -0.03f + (i / 3) * 0.06f), new Vector3(0.05f, 0.012f, 0.05f), "BrownSauce");
        for (int i = 0; i < 4; i++)
            P(PrimitiveType.Cube, b, new Vector3(-0.09f + i * 0.06f, 0.09f, 0), new Vector3(0.008f, 0.004f, 0.11f), "Mayo", new Vector3(0, 25, 0));
        Scatter(b, new Vector3(0, 0.095f, 0), new Vector3(0.08f, 0.005f, 0.04f), 10, PrimitiveType.Cube, new Vector3(0.02f, 0.002f, 0.015f), "Peanut");   // 柴魚片
    }

    static void Crepe(Transform parent, Vector3 pos, bool strawberry)
    {
        var c = G("Crepe", parent, pos);
        for (int k = 0; k < 4; k++)
            P(PrimitiveType.Cylinder, c, new Vector3(0, k * 0.045f, 0), new Vector3(0.02f + k * 0.022f, 0.025f, 0.02f + k * 0.022f), "Fried");
        P(PrimitiveType.Sphere, c, new Vector3(0, 0.19f, 0), Vector3.one * 0.08f, "Mayo");
        Scatter(c, new Vector3(0, 0.21f, 0.02f), new Vector3(0.025f, 0.01f, 0.01f), 3, PrimitiveType.Sphere, new Vector3(0.035f, 0.04f, 0.035f), strawberry ? "Strawberry" : "Banana");
        if (!strawberry) P(PrimitiveType.Sphere, c, new Vector3(0, 0.235f, 0), new Vector3(0.06f, 0.015f, 0.06f), "Chocolate");
    }

    static void Sealer(Transform s, Vector3 pos)
    {
        var m = G("SealingMachine", s, pos);
        P(PrimitiveType.Cube, m, new Vector3(0, 0.05f, 0), new Vector3(0.28f, 0.1f, 0.28f), "Shirt1");
        P(PrimitiveType.Cube, m, new Vector3(0, 0.2f, -0.1f), new Vector3(0.28f, 0.3f, 0.08f), "Shirt1");
        P(PrimitiveType.Cube, m, new Vector3(0, 0.33f, 0f), new Vector3(0.24f, 0.06f, 0.22f), "Shirt1");
        P(PrimitiveType.Cylinder, m, new Vector3(0, 0.11f, 0), new Vector3(0.1f, 0.01f, 0.1f), "Black");
        P(PrimitiveType.Cylinder, m, new Vector3(0.18f, 0.32f, 0), new Vector3(0.02f, 0.1f, 0.02f), "Shirt3", new Vector3(0, 0, -60));
        P(PrimitiveType.Cube, m, new Vector3(0, 0.2f, -0.059f), new Vector3(0.1f, 0.06f, 0.005f), "Screen");
    }
}
