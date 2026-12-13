using UnityEngine;

// 商品攤細節：做成看得出是什麼的樣子（手機殼、墨鏡、包包、伴手禮…）
public static partial class MarketBuilder
{
    static readonly string[] Colors4 = { "Shirt1", "Shirt2", "Shirt3", "Shirt4", "Pink", "Plush3", "Veg", "Plush4" };

    static void BuildGoodsDecor(Transform s, StallInfo info)
    {
        switch (info.name)
        {
            case "夜市服飾": Clothing(s); break;
            case "飾品小舖": Accessories(s); break;
            case "手機殼配件": PhoneCases(s); break;
            case "墨鏡眼鏡": Sunglasses(s); break;
            case "包包皮件": Bags(s); break;
            case "台灣伴手禮": Souvenirs(s); break;
            case "懷舊童玩": Toys(s); break;
            case "刮刮樂": ScratchCards(s); break;
            case "算命攤": Fortune(s); break;
            default: BuildStreetBGoods(s, info); break;
        }
    }

    static void Pegboard(Transform s, float width = 3.6f, float height = 1.4f)
    {
        P(PrimitiveType.Cube, s, new Vector3(0, 1.75f, -1.36f), new Vector3(width, height, 0.04f), "LightWood");
    }

    // 圓角長方形（用方塊加四個圓柱角做出來）
    static void RoundedRect(Transform parent, Vector3 pos, float w, float h, float depth, float r, string mat)
    {
        P(PrimitiveType.Cube, parent, pos, new Vector3(w - 2f * r, h, depth), mat);
        P(PrimitiveType.Cube, parent, pos, new Vector3(w, h - 2f * r, depth), mat);
        foreach (var x in new[] { -w / 2f + r, w / 2f - r })
            foreach (var y in new[] { -h / 2f + r, h / 2f - r })
                P(PrimitiveType.Cylinder, parent, pos + new Vector3(x, y, 0), new Vector3(2f * r, depth / 2f, 2f * r), mat, new Vector3(90, 0, 0));
    }

    // ---------- 手機殼 ----------

    static void PhoneCase(Transform parent, Vector3 pos, string color, int pattern)
    {
        var c = G("PhoneCase", parent, pos);
        RoundedRect(c, Vector3.zero, 0.11f, 0.22f, 0.012f, 0.018f, color);
        // 相機孔：深色圓角方塊加三個鏡頭
        RoundedRect(c, new Vector3(-0.025f, 0.07f, 0.008f), 0.05f, 0.05f, 0.006f, 0.01f, "Black");
        P(PrimitiveType.Cylinder, c, new Vector3(-0.036f, 0.082f, 0.012f), new Vector3(0.018f, 0.003f, 0.018f), "Silver", new Vector3(90, 0, 0));
        P(PrimitiveType.Cylinder, c, new Vector3(-0.036f, 0.058f, 0.012f), new Vector3(0.018f, 0.003f, 0.018f), "Silver", new Vector3(90, 0, 0));
        P(PrimitiveType.Cylinder, c, new Vector3(-0.014f, 0.07f, 0.012f), new Vector3(0.016f, 0.003f, 0.016f), "Silver", new Vector3(90, 0, 0));
        // 圖案
        switch (pattern % 4)
        {
            case 0:   // 愛心
                P(PrimitiveType.Sphere, c, new Vector3(-0.012f, -0.02f, 0.008f), new Vector3(0.03f, 0.03f, 0.006f), "Strawberry");
                P(PrimitiveType.Sphere, c, new Vector3(0.012f, -0.02f, 0.008f), new Vector3(0.03f, 0.03f, 0.006f), "Strawberry");
                P(PrimitiveType.Cube, c, new Vector3(0, -0.035f, 0.008f), new Vector3(0.03f, 0.03f, 0.005f), "Strawberry", new Vector3(0, 0, 45));
                break;
            case 1:   // 條紋
                for (int i = 0; i < 4; i++)
                    P(PrimitiveType.Cube, c, new Vector3(0, -0.07f + i * 0.03f, 0.008f), new Vector3(0.1f, 0.01f, 0.004f), "Shirt1");
                break;
            case 2:   // 小熊臉
                P(PrimitiveType.Cylinder, c, new Vector3(0, -0.03f, 0.008f), new Vector3(0.06f, 0.003f, 0.06f), "Plush2", new Vector3(90, 0, 0));
                P(PrimitiveType.Cylinder, c, new Vector3(-0.025f, 0.0f, 0.008f), new Vector3(0.022f, 0.003f, 0.022f), "Plush2", new Vector3(90, 0, 0));
                P(PrimitiveType.Cylinder, c, new Vector3(0.025f, 0.0f, 0.008f), new Vector3(0.022f, 0.003f, 0.022f), "Plush2", new Vector3(90, 0, 0));
                break;
            default:  // 珍奶圖案
                P(PrimitiveType.Cube, c, new Vector3(0, -0.03f, 0.008f), new Vector3(0.035f, 0.05f, 0.004f), "MilkTea");
                for (int i = 0; i < 3; i++)
                    P(PrimitiveType.Sphere, c, new Vector3(-0.01f + i * 0.01f, -0.05f, 0.011f), Vector3.one * 0.008f, "Pearl");
                P(PrimitiveType.Cube, c, new Vector3(0.005f, 0.0f, 0.008f), new Vector3(0.005f, 0.03f, 0.004f), "Straw");
                break;
        }
    }

    static void PhoneCases(Transform s)
    {
        Counter(s);
        Pegboard(s);
        // 牆上一排排掛著的手機殼（有掛勾）
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 12; c++)
            {
                var pos = new Vector3(-1.55f + c * 0.28f, 1.35f + r * 0.38f, -1.3f);
                P(PrimitiveType.Cylinder, s, pos + new Vector3(0, 0.14f, 0.02f), new Vector3(0.008f, 0.03f, 0.008f), "Silver", new Vector3(90, 0, 0));
                PhoneCase(s, pos, Colors4[(c + r * 3) % Colors4.Length], c + r);
            }
        // 櫃台上：手機展示架、捲起來的充電線
        for (int i = 0; i < 3; i++)
        {
            var stand = G("PhoneStand", s, new Vector3(-1.2f + i * 0.4f, T, 1.0f));
            P(PrimitiveType.Cube, stand, new Vector3(0, 0.01f, 0), new Vector3(0.12f, 0.02f, 0.1f), "Black");
            var phone = G("Phone", stand, new Vector3(0, 0.13f, -0.02f));
            phone.localRotation = Quaternion.Euler(-15, 180, 0);
            RoundedRect(phone, Vector3.zero, 0.1f, 0.21f, 0.01f, 0.015f, Colors4[i + 1]);
            RoundedRect(phone, new Vector3(0, 0, -0.006f), 0.09f, 0.195f, 0.004f, 0.012f, "Screen");
        }
        for (int i = 0; i < 4; i++)
        {
            var cable = G("ChargingCable", s, new Vector3(0.3f + i * 0.35f, T + 0.01f, 1.0f));
            for (int k = 0; k < 14; k++)
            {
                float a = k * Mathf.PI * 2f / 14f;
                P(PrimitiveType.Cube, cable, new Vector3(Mathf.Cos(a) * 0.07f, 0.005f, Mathf.Sin(a) * 0.07f), new Vector3(0.035f, 0.008f, 0.008f), i % 2 == 0 ? "Shirt1" : "Black",
                    new Vector3(0, -a * Mathf.Rad2Deg + 90f, 0));
            }
            P(PrimitiveType.Cube, cable, new Vector3(0.09f, 0.01f, 0), new Vector3(0.03f, 0.015f, 0.02f), "Silver");
        }
    }

    // ---------- 墨鏡 ----------

    static void Glasses(Transform parent, Vector3 pos, string frame, string lens, bool heart = false)
    {
        var g = G("Glasses", parent, pos);
        foreach (var x in new[] { -0.045f, 0.045f })
        {
            if (heart)
            {
                P(PrimitiveType.Sphere, g, new Vector3(x - 0.012f, 0.008f, 0), new Vector3(0.035f, 0.035f, 0.008f), lens);
                P(PrimitiveType.Sphere, g, new Vector3(x + 0.012f, 0.008f, 0), new Vector3(0.035f, 0.035f, 0.008f), lens);
                P(PrimitiveType.Cube, g, new Vector3(x, -0.008f, 0), new Vector3(0.035f, 0.035f, 0.007f), lens, new Vector3(0, 0, 45));
            }
            else
            {
                P(PrimitiveType.Cylinder, g, new Vector3(x, 0, -0.002f), new Vector3(0.07f, 0.003f, 0.055f), frame, new Vector3(90, 0, 0));
                P(PrimitiveType.Cylinder, g, new Vector3(x, 0, 0.001f), new Vector3(0.06f, 0.003f, 0.047f), lens, new Vector3(90, 0, 0));
            }
        }
        P(PrimitiveType.Cube, g, new Vector3(0, 0.01f, 0), new Vector3(0.03f, 0.006f, 0.006f), frame);
        foreach (var x in new[] { -0.08f, 0.08f })
            P(PrimitiveType.Cube, g, new Vector3(x, 0.01f, -0.06f), new Vector3(0.005f, 0.006f, 0.12f), frame);
    }

    static void Sunglasses(Transform s)
    {
        Counter(s);
        // 三層旋轉展示架
        for (int k = 0; k < 2; k++)
        {
            var stand = G("GlassesStand", s, new Vector3(-1.0f + k * 1.6f, T, 0.85f));
            P(PrimitiveType.Cylinder, stand, new Vector3(0, 0.45f, 0), new Vector3(0.03f, 0.45f, 0.03f), "Silver");
            for (int tier = 0; tier < 3; tier++)
            {
                float y = 0.2f + tier * 0.28f;
                P(PrimitiveType.Cylinder, stand, new Vector3(0, y, 0), new Vector3(0.5f - tier * 0.08f, 0.01f, 0.5f - tier * 0.08f), "Black");
                int n = 6 - tier;
                for (int i = 0; i < n; i++)
                {
                    float a = i * Mathf.PI * 2f / n;
                    float rad = 0.2f - tier * 0.04f;
                    var gpos = new Vector3(Mathf.Cos(a) * rad, y + 0.03f, Mathf.Sin(a) * rad);
                    var gl = G("Display", stand, gpos, -a * Mathf.Rad2Deg + 90f);
                    Glasses(gl, Vector3.zero, i % 2 == 0 ? "Black" : "Gold", i % 3 == 0 ? "Plush3" : "Black", k == 1 && i % 2 == 1);
                }
            }
        }
        // 試戴鏡子
        var mirror = G("Mirror", s, new Vector3(0.25f, T, 0.9f), 180f);
        P(PrimitiveType.Cube, mirror, new Vector3(0, 0.02f, 0), new Vector3(0.2f, 0.04f, 0.12f), "Black");
        P(PrimitiveType.Cube, mirror, new Vector3(0, 0.2f, 0), new Vector3(0.22f, 0.32f, 0.01f), "Silver", new Vector3(10, 0, 0));
        // 牆上也掛滿眼鏡
        Pegboard(s);
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 9; c++)
                Glasses(s, new Vector3(-1.6f + c * 0.4f, 1.3f + r * 0.4f, -1.3f), r == 1 ? "Gold" : "Black", r == 2 ? "Pink" : "Black", r == 2);
    }

    // ---------- 包包 ----------

    static void Bag(Transform parent, Vector3 pos, string color, bool hanging)
    {
        var b = G("Bag", parent, pos);
        RoundedRect(b, Vector3.zero, 0.26f, 0.2f, 0.07f, 0.03f, color);
        P(PrimitiveType.Cube, b, new Vector3(0, 0.05f, 0.037f), new Vector3(0.25f, 0.1f, 0.008f), "Pork");   // 蓋子
        P(PrimitiveType.Cube, b, new Vector3(0, 0.0f, 0.043f), new Vector3(0.04f, 0.03f, 0.006f), "Gold");  // 扣環
        // 背帶（一圈小段組成的弧形）
        for (int k = 0; k <= 10; k++)
        {
            float t = k / 10f;
            float x = Mathf.Lerp(-0.12f, 0.12f, t);
            float y = 0.1f + Mathf.Sin(t * Mathf.PI) * (hanging ? 0.18f : 0.08f);
            P(PrimitiveType.Cube, b, new Vector3(x, y, 0), new Vector3(0.03f, 0.012f, 0.012f), "Black", new Vector3(0, 0, Mathf.Cos(t * Mathf.PI) * (hanging ? 55f : 30f)));
        }
    }

    static void Bags(Transform s)
    {
        Counter(s);
        Pegboard(s);
        for (int r = 0; r < 2; r++)
            for (int c = 0; c < 7; c++)
            {
                var pos = new Vector3(-1.5f + c * 0.5f, 1.3f + r * 0.55f, -1.28f);
                P(PrimitiveType.Cylinder, s, pos + new Vector3(0, 0.3f, 0), new Vector3(0.01f, 0.03f, 0.01f), "Silver", new Vector3(90, 0, 0));
                Bag(s, pos, Colors4[(c + r * 2) % Colors4.Length], true);
            }
        // 櫃台上：動物造型零錢包
        for (int i = 0; i < 6; i++)
        {
            var p = G("CoinPurse", s, new Vector3(-1.5f + i * 0.5f, T, 1.0f), R(-20, 20));
            string col = Colors4[(i + 3) % Colors4.Length];
            P(PrimitiveType.Sphere, p, new Vector3(0, 0.05f, 0), new Vector3(0.16f, 0.1f, 0.06f), col);
            P(PrimitiveType.Sphere, p, new Vector3(-0.05f, 0.1f, 0), new Vector3(0.04f, 0.04f, 0.03f), col);
            P(PrimitiveType.Sphere, p, new Vector3(0.05f, 0.1f, 0), new Vector3(0.04f, 0.04f, 0.03f), col);
            P(PrimitiveType.Cube, p, new Vector3(0, 0.09f, 0), new Vector3(0.12f, 0.006f, 0.065f), "Silver");   // 拉鍊
            P(PrimitiveType.Sphere, p, new Vector3(-0.03f, 0.06f, 0.03f), Vector3.one * 0.012f, "Black");
            P(PrimitiveType.Sphere, p, new Vector3(0.03f, 0.06f, 0.03f), Vector3.one * 0.012f, "Black");
        }
    }

    // ---------- 衣服 ----------

    static void Clothing(Transform s)
    {
        Counter(s);
        P(PrimitiveType.Cylinder, s, new Vector3(0, 2.15f, -1.1f), new Vector3(0.03f, 2.1f, 0.03f), "Steel", new Vector3(0, 0, 90));
        string[] shirts = { "Shirt1", "Shirt2", "Shirt3", "Shirt4", "Black", "Shirt1", "Shirt2" };
        for (int i = 0; i < 7; i++)
        {
            var shirt = G("TShirt", s, new Vector3(-1.8f + i * 0.6f, 1.75f, -1.05f));
            string m = shirts[i];
            P(PrimitiveType.Cylinder, shirt, new Vector3(0, 0.38f, 0), new Vector3(0.012f, 0.1f, 0.012f), "Silver");   // 衣架勾
            P(PrimitiveType.Cube, shirt, new Vector3(0, 0.28f, 0), new Vector3(0.4f, 0.015f, 0.015f), "Wood");
            P(PrimitiveType.Cube, shirt, Vector3.zero, new Vector3(0.42f, 0.55f, 0.03f), m);
            P(PrimitiveType.Cube, shirt, new Vector3(-0.27f, 0.18f, 0), new Vector3(0.17f, 0.16f, 0.03f), m, new Vector3(0, 0, 25));
            P(PrimitiveType.Cube, shirt, new Vector3(0.27f, 0.18f, 0), new Vector3(0.17f, 0.16f, 0.03f), m, new Vector3(0, 0, -25));
            P(PrimitiveType.Cylinder, shirt, new Vector3(0, 0.27f, 0.016f), new Vector3(0.12f, 0.002f, 0.06f), "Black", new Vector3(90, 0, 0));   // 領口
            // 印字：TAIWAN／台灣
            string text = i % 2 == 0 ? "TAIWAN" : "台灣";
            Color tc = m == "Shirt1" || m == "Shirt4" ? new Color(0.1f, 0.2f, 0.6f) : Color.white;
            WorldText(text, shirt, shirt.TransformPoint(new Vector3(0, 0.02f, 0.018f)), s.rotation * Quaternion.Euler(0, 180, 0), 60, tc, 0.0018f, new Vector2(200, 80));
        }
        // 漁夫帽
        for (int i = 0; i < 4; i++)
        {
            var hat = G("BucketHat", s, new Vector3(-1.6f + i * 0.42f, T, 0.95f));
            string m = Colors4[(i + 1) % 4];
            P(PrimitiveType.Cylinder, hat, new Vector3(0, 0.012f, 0), new Vector3(0.34f, 0.012f, 0.34f), m);
            P(PrimitiveType.Cylinder, hat, new Vector3(0, 0.07f, 0), new Vector3(0.22f, 0.06f, 0.22f), m);
            P(PrimitiveType.Cylinder, hat, new Vector3(0, 0.035f, 0), new Vector3(0.225f, 0.012f, 0.225f), "Black");
        }
        // 藍白拖：白色鞋底、藍色鞋帶
        for (int i = 0; i < 3; i++)
            for (int k = 0; k < 2; k++)
            {
                var slipper = G("Slipper", s, new Vector3(0.4f + i * 0.45f + k * 0.13f, T, 0.95f), 180f);
                P(PrimitiveType.Capsule, slipper, new Vector3(0, 0.012f, 0), new Vector3(0.1f, 0.13f, 0.02f), "Shirt1", new Vector3(90, 0, 0));
                P(PrimitiveType.Capsule, slipper, new Vector3(0, 0.026f, 0), new Vector3(0.095f, 0.125f, 0.008f), "Shirt2", new Vector3(90, 0, 0));
                P(PrimitiveType.Cube, slipper, new Vector3(0, 0.05f, 0.04f), new Vector3(0.1f, 0.03f, 0.05f), "Shirt2");
            }
    }

    // ---------- 飾品 ----------

    static void Accessories(Transform s)
    {
        Counter(s);
        // 絨布展示板
        var board = G("VelvetBoard", s, new Vector3(-0.6f, T, 0.85f));
        P(PrimitiveType.Cube, board, new Vector3(0, 0.02f, 0), new Vector3(1.6f, 0.04f, 0.5f), "Velvet");
        // 珠珠手鍊
        for (int b = 0; b < 6; b++)
        {
            var bracelet = G("Bracelet", board, new Vector3(-0.65f + b * 0.26f, 0.05f, -0.1f));
            for (int k = 0; k < 14; k++)
            {
                float a = k * Mathf.PI * 2f / 14f;
                P(PrimitiveType.Sphere, bracelet, new Vector3(Mathf.Cos(a) * 0.07f, 0, Mathf.Sin(a) * 0.07f), Vector3.one * 0.022f,
                    Colors4[(k + b) % Colors4.Length]);
            }
        }
        // 蝴蝶結、小熊髮夾
        for (int i = 0; i < 6; i++)
        {
            var clip = G("HairClip", board, new Vector3(-0.65f + i * 0.26f, 0.05f, 0.13f));
            string m = Colors4[(i + 2) % Colors4.Length];
            P(PrimitiveType.Sphere, clip, new Vector3(-0.03f, 0.005f, 0), new Vector3(0.05f, 0.015f, 0.04f), m);
            P(PrimitiveType.Sphere, clip, new Vector3(0.03f, 0.005f, 0), new Vector3(0.05f, 0.015f, 0.04f), m);
            P(PrimitiveType.Sphere, clip, new Vector3(0, 0.01f, 0), Vector3.one * 0.02f, "Gold");
        }
        // 耳環卡：小珍奶耳環
        for (int i = 0; i < 4; i++)
        {
            var card = G("EarringCard", s, new Vector3(0.7f + i * 0.35f, T, 0.85f));
            P(PrimitiveType.Cube, card, new Vector3(0, 0.12f, 0), new Vector3(0.18f, 0.24f, 0.01f), "PaperWhite", new Vector3(-10, 0, 0));
            foreach (var x in new[] { -0.04f, 0.04f })
            {
                P(PrimitiveType.Cylinder, card, new Vector3(x, 0.12f, 0.012f), new Vector3(0.02f, 0.02f, 0.02f), "MilkTea");
                P(PrimitiveType.Sphere, card, new Vector3(x, 0.105f, 0.022f), Vector3.one * 0.007f, "Pearl");
            }
        }
    }

    // ---------- 伴手禮 ----------

    static void Souvenirs(Transform s)
    {
        Counter(s);
        // 鳳梨酥禮盒：金色盒子、紅色緞帶、標籤
        for (int i = 0; i < 3; i++)
            for (int k = 0; k < 2; k++)
            {
                var box = G("PineappleCakeBox", s, new Vector3(-1.5f + i * 0.4f, T + k * 0.1f, 0.95f));
                P(PrimitiveType.Cube, box, new Vector3(0, 0.05f, 0), new Vector3(0.34f, 0.1f, 0.24f), "Gold");
                P(PrimitiveType.Cube, box, new Vector3(0, 0.05f, 0), new Vector3(0.05f, 0.102f, 0.242f), "Sauce");
                if (k == 1)
                    WorldText("鳳梨酥\n<size=24>Pineapple Cake</size>", s, s.TransformPoint(new Vector3(-1.5f + i * 0.4f, T + 0.15f, 1.075f)), s.rotation * Quaternion.Euler(0, 180, 0),
                        40, new Color(0.6f, 0.05f, 0.05f), 0.0018f, new Vector2(240, 100));
            }
        // 拆開的一盒，看得到裡面方形的鳳梨酥
        var open = G("OpenBox", s, new Vector3(-0.25f, T, 0.95f));
        P(PrimitiveType.Cube, open, new Vector3(0, 0.02f, 0), new Vector3(0.34f, 0.04f, 0.24f), "Gold");
        for (int i = 0; i < 6; i++)
            P(PrimitiveType.Cube, open, new Vector3(-0.1f + (i % 3) * 0.1f, 0.05f, -0.05f + (i / 3) * 0.1f), new Vector3(0.08f, 0.03f, 0.07f), "Fried");
        // 牛軋糖玻璃罐
        var jar = G("NougatJar", s, new Vector3(0.4f, T, 0.9f));
        Scatter(jar, new Vector3(0, 0.1f, 0), new Vector3(0.06f, 0.07f, 0.06f), 18, PrimitiveType.Cube, new Vector3(0.04f, 0.02f, 0.025f), "PaperWhite");
        P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.11f, 0), new Vector3(0.22f, 0.11f, 0.22f), "Cup");
        P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.23f, 0), new Vector3(0.2f, 0.02f, 0.2f), "Sauce");
        // 茶葉罐
        for (int i = 0; i < 4; i++)
        {
            var can = G("TeaCan", s, new Vector3(0.9f + i * 0.28f, T, 0.95f));
            P(PrimitiveType.Cylinder, can, new Vector3(0, 0.1f, 0), new Vector3(0.14f, 0.1f, 0.14f), "TeaGreen");
            P(PrimitiveType.Cylinder, can, new Vector3(0, 0.205f, 0), new Vector3(0.145f, 0.01f, 0.145f), "Gold");
            P(PrimitiveType.Cylinder, can, new Vector3(0, 0.1f, 0), new Vector3(0.142f, 0.03f, 0.142f), "Gold");
        }
        WorldText("高山茶\n<size=24>Oolong Tea</size>", s, s.TransformPoint(new Vector3(1.32f, T + 0.32f, 0.95f)), s.rotation * Quaternion.Euler(0, 180, 0),
            40, new Color(1f, 0.9f, 0.5f), 0.0022f, new Vector2(240, 100));
        // 背後的貨架
        for (int r = 0; r < 2; r++)
        {
            P(PrimitiveType.Cube, s, new Vector3(0, 1.3f + r * 0.45f, -1.25f), new Vector3(3.6f, 0.03f, 0.3f), "Wood");
            for (int i = 0; i < 8; i++)
                P(PrimitiveType.Cube, s, new Vector3(-1.6f + i * 0.45f, 1.37f + r * 0.45f, -1.25f), new Vector3(0.34f, 0.1f, 0.22f), r == 0 ? "Gold" : "TeaGreen");
        }
    }

    // ---------- 童玩 ----------

    static void Toys(Transform s)
    {
        Counter(s);
        // 陀螺：木頭身體、彩色環、金屬尖
        for (int i = 0; i < 5; i++)
        {
            var top = G("SpinningTop", s, new Vector3(-1.6f + i * 0.25f, T, 0.95f));
            P(PrimitiveType.Cylinder, top, new Vector3(0, 0.015f, 0), new Vector3(0.012f, 0.015f, 0.012f), "Silver");
            P(PrimitiveType.Cylinder, top, new Vector3(0, 0.04f, 0), new Vector3(0.05f, 0.01f, 0.05f), "Wood");
            P(PrimitiveType.Cylinder, top, new Vector3(0, 0.065f, 0), new Vector3(0.09f, 0.015f, 0.09f), "Wood");
            P(PrimitiveType.Cylinder, top, new Vector3(0, 0.085f, 0), new Vector3(0.1f, 0.006f, 0.1f), Colors4[i % Colors4.Length]);
            P(PrimitiveType.Cylinder, top, new Vector3(0, 0.1f, 0), new Vector3(0.06f, 0.01f, 0.06f), "Wood");
        }
        // 竹蜻蜓
        for (int i = 0; i < 5; i++)
        {
            var d = G("BambooDragonfly", s, new Vector3(-0.3f + i * 0.2f, T, 0.95f), i * 30f);
            P(PrimitiveType.Cylinder, d, new Vector3(0, 0.1f, 0), new Vector3(0.008f, 0.1f, 0.008f), "Bamboo");
            P(PrimitiveType.Cube, d, new Vector3(0, 0.2f, 0), new Vector3(0.22f, 0.004f, 0.03f), "Bamboo", new Vector3(12, 0, 0));
        }
        // 泡泡槍和飄在空中的泡泡
        for (int i = 0; i < 3; i++)
        {
            var gun = G("BubbleGun", s, new Vector3(0.8f + i * 0.4f, T, 0.95f), 180f - 20f);
            string m = Colors4[(i + 2) % Colors4.Length];
            P(PrimitiveType.Capsule, gun, new Vector3(0, 0.09f, 0), new Vector3(0.08f, 0.09f, 0.08f), m, new Vector3(90, 0, 0));
            P(PrimitiveType.Cylinder, gun, new Vector3(0, 0.09f, 0.12f), new Vector3(0.06f, 0.02f, 0.06f), "Shirt4", new Vector3(90, 0, 0));
            P(PrimitiveType.Cube, gun, new Vector3(0, 0.035f, -0.04f), new Vector3(0.04f, 0.08f, 0.05f), m, new Vector3(-15, 0, 0));
        }
        for (int i = 0; i < 10; i++)
            P(PrimitiveType.Sphere, s, new Vector3(R(0.6f, 1.8f), R(1.3f, 2.0f), R(0.9f, 1.5f)), Vector3.one * R(0.04f, 0.1f), "Bubble");
        // 牆上掛著風車和彈弓
        Pegboard(s);
        for (int i = 0; i < 6; i++)
        {
            var pin = G("Pinwheel", s, new Vector3(-1.5f + i * 0.6f, 1.75f, -1.3f));
            for (int k = 0; k < 4; k++)
                P(PrimitiveType.Cube, pin, Vector3.zero, new Vector3(0.18f, 0.06f, 0.005f), Colors4[(i + k) % Colors4.Length], new Vector3(0, 0, k * 45f));
            P(PrimitiveType.Sphere, pin, new Vector3(0, 0, 0.01f), Vector3.one * 0.03f, "Gold");
        }
    }

    // ---------- 刮刮樂 ----------

    static void ScratchCards(Transform s)
    {
        Counter(s);
        Pegboard(s);
        // 牆上掛滿彩色刮刮樂，銀色是要刮開的地方
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 10; c++)
            {
                var card = G("ScratchCard", s, new Vector3(-1.6f + c * 0.36f, 1.3f + r * 0.4f, -1.3f));
                P(PrimitiveType.Cube, card, Vector3.zero, new Vector3(0.24f, 0.32f, 0.005f), Colors4[(c + r) % Colors4.Length]);
                P(PrimitiveType.Cube, card, new Vector3(0, -0.04f, 0.004f), new Vector3(0.18f, 0.14f, 0.003f), "Silver");
                P(PrimitiveType.Cube, card, new Vector3(0, 0.1f, 0.004f), new Vector3(0.18f, 0.05f, 0.003f), "Gold");
            }
        WorldText("刮刮樂 SCRATCH & WIN!\n<size=36>最高 20 倍  Win up to 20x</size>", s, s.TransformPoint(new Vector3(0, 2.15f, -1.28f)), s.rotation * Quaternion.Euler(0, 180, 0),
            56, new Color(1f, 0.85f, 0.2f), 0.004f, new Vector2(800, 150));
        // 櫃台：一疊刮刮樂和刮開的卡
        for (int i = 0; i < 3; i++)
        {
            var stack = G("CardStack", s, new Vector3(-1.0f + i * 0.5f, T, 0.95f), R(-10, 10));
            for (int k = 0; k < 5; k++)
                P(PrimitiveType.Cube, stack, new Vector3(0, 0.003f + k * 0.004f, 0), new Vector3(0.24f, 0.003f, 0.32f), Colors4[i + 1]);
            P(PrimitiveType.Cube, stack, new Vector3(0, 0.025f, -0.04f), new Vector3(0.18f, 0.003f, 0.14f), "Silver");
        }
        Scatter(s, new Vector3(1.2f, T + 0.01f, 0.95f), new Vector3(0.15f, 0, 0.1f), 10, PrimitiveType.Cylinder, new Vector3(0.05f, 0.004f, 0.05f), "Gold");   // 硬幣
    }

    // ---------- 算命 ----------

    static void Fortune(Transform s)
    {
        // 鋪紅布的桌子（取代一般櫃台）
        P(PrimitiveType.Cube, s, new Vector3(0, 0.45f, 0.9f), new Vector3(2.6f, 0.9f, 0.8f), "Wood", null).AddComponent<BoxCollider>();
        P(PrimitiveType.Cube, s, new Vector3(0, 0.91f, 0.9f), new Vector3(2.7f, 0.03f, 0.9f), "RedCloth");
        P(PrimitiveType.Cube, s, new Vector3(0, 0.6f, 1.355f), new Vector3(2.7f, 0.6f, 0.01f), "RedCloth");
        WorldText("算命  Fortune Telling", s, s.TransformPoint(new Vector3(0, 0.65f, 1.37f)), s.rotation * Quaternion.Euler(0, 180, 0),
            60, new Color(1f, 0.85f, 0.3f), 0.004f, new Vector2(700, 100));
        float top = 0.93f;
        // 籤筒：竹筒插滿籤
        var cup = G("FortuneSticks", s, new Vector3(-0.7f, top, 0.85f));
        P(PrimitiveType.Cylinder, cup, new Vector3(0, 0.12f, 0), new Vector3(0.14f, 0.12f, 0.14f), "Bamboo");
        for (int i = 0; i < 18; i++)
        {
            var stick = G("Stick", cup, new Vector3(R(-0.04f, 0.04f), 0.25f, R(-0.04f, 0.04f)));
            stick.localRotation = Quaternion.Euler(R(-8, 8), 0, R(-8, 8));
            P(PrimitiveType.Cube, stick, Vector3.zero, new Vector3(0.012f, 0.26f, 0.004f), "Bamboo");
            P(PrimitiveType.Cube, stick, new Vector3(0, 0.11f, 0), new Vector3(0.013f, 0.04f, 0.005f), "Sauce");
        }
        // 筊杯（一對紅色月牙）
        for (int i = 0; i < 2; i++)
            P(PrimitiveType.Sphere, s, new Vector3(-0.3f + i * 0.14f, top + 0.02f, 0.95f), new Vector3(0.11f, 0.04f, 0.06f), "Sauce", new Vector3(0, 30 - i * 60, i == 0 ? 0 : 180));
        // 燭台、線裝書、羅盤
        var lamp = G("Lamp", s, new Vector3(0.6f, top, 0.8f));
        P(PrimitiveType.Cylinder, lamp, new Vector3(0, 0.08f, 0), new Vector3(0.08f, 0.08f, 0.08f), "Gold");
        P(PrimitiveType.Sphere, lamp, new Vector3(0, 0.2f, 0), new Vector3(0.04f, 0.07f, 0.04f), "Bulb");
        PointLight(lamp, new Vector3(0, 0.3f, 0.1f), new Color(1f, 0.6f, 0.3f), 1f, 2f);
        P(PrimitiveType.Cube, s, new Vector3(0.1f, top + 0.02f, 1.0f), new Vector3(0.3f, 0.04f, 0.22f), "Paper", new Vector3(0, 15, 0));
        var compass = G("Compass", s, new Vector3(1.0f, top, 0.95f));
        P(PrimitiveType.Cylinder, compass, new Vector3(0, 0.015f, 0), new Vector3(0.3f, 0.015f, 0.3f), "Gold");
        P(PrimitiveType.Cylinder, compass, new Vector3(0, 0.032f, 0), new Vector3(0.2f, 0.004f, 0.2f), "Sauce");
        P(PrimitiveType.Cube, compass, new Vector3(0, 0.04f, 0), new Vector3(0.015f, 0.006f, 0.16f), "Black");
        // 背牆掛的布條
        P(PrimitiveType.Cube, s, new Vector3(0, 1.8f, -1.35f), new Vector3(1.2f, 1.2f, 0.02f), "RedCloth");
        WorldText("指點迷津\n<size=30>Know your fortune</size>", s, s.TransformPoint(new Vector3(0, 1.8f, -1.33f)), s.rotation * Quaternion.Euler(0, 180, 0),
            70, new Color(1f, 0.85f, 0.3f), 0.0035f, new Vector2(320, 200));
    }
}
