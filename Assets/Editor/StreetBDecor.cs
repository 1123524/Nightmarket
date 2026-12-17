using UnityEngine;

// 老街的攤位細節、公共設施、新遊戲機台和盡頭廣場
public static partial class MarketBuilder
{
    static void CreateStreetBMaterials()
    {
        Mat("BloodCake", new Color(0.18f, 0.08f, 0.1f), 0.5f);
        Mat("Taro", new Color(0.65f, 0.5f, 0.8f), 0.3f);
        Mat("Stone", new Color(0.45f, 0.43f, 0.42f), 0.2f);
        Mat("SweetPotato", new Color(0.55f, 0.25f, 0.3f), 0.3f);
        Mat("Mushroom", new Color(0.95f, 0.9f, 0.78f), 0.3f);
        Mat("Duck", new Color(0.32f, 0.16f, 0.08f), 0.6f);
        Mat("Canvas", new Color(0.98f, 0.97f, 0.94f));
        Mat("Pencil", new Color(0.2f, 0.2f, 0.22f));
        Mat("Brick", new Color(0.6f, 0.28f, 0.2f), 0.2f);
        Mat("RoofTile", new Color(0.15f, 0.35f, 0.3f), 0.3f);
        Mat("Leaf", new Color(0.2f, 0.5f, 0.2f));
        Mat("Pot", new Color(0.55f, 0.35f, 0.25f));
        Mat("White", new Color(0.95f, 0.93f, 0.88f));
        Transparent("GrassJelly", new Color(0.12f, 0.08f, 0.06f, 0.85f));
        Transparent("Syrup", new Color(0.8f, 0.5f, 0.2f, 0.55f));
    }

    // ---------- 老街小吃 ----------

    static bool BuildStreetBFood(Transform s, StallInfo info)
    {
        switch (info.name)
        {
            case "肉圓":
            {
                // 大鍋溫油泡著半透明的肉圓
                var pot = G("BawanPot", s, new Vector3(-0.9f, T, 0.75f));
                P(PrimitiveType.Cylinder, pot, new Vector3(0, 0.12f, 0), new Vector3(0.75f, 0.12f, 0.75f), "Steel");
                P(PrimitiveType.Cylinder, pot, new Vector3(0, 0.235f, 0), new Vector3(0.7f, 0.005f, 0.7f), "Oil");
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI * 2f / 8f;
                    P(PrimitiveType.Sphere, pot, new Vector3(Mathf.Cos(a) * 0.2f, 0.25f, Mathf.Sin(a) * 0.2f), new Vector3(0.11f, 0.05f, 0.11f), "Starch");
                    P(PrimitiveType.Sphere, pot, new Vector3(Mathf.Cos(a) * 0.2f, 0.25f, Mathf.Sin(a) * 0.2f), new Vector3(0.06f, 0.03f, 0.06f), "Pork");
                }
                Steam(pot, new Vector3(0, 0.28f, 0), new Vector2(0.5f, 0.5f));
                for (int i = 0; i < 3; i++)
                {
                    var b = G("BawanBowl", s, new Vector3(0.3f + i * 0.45f, T, 1.0f));
                    P(PrimitiveType.Cylinder, b, new Vector3(0, 0.02f, 0), new Vector3(0.2f, 0.02f, 0.2f), "PaperWhite");
                    P(PrimitiveType.Sphere, b, new Vector3(0, 0.06f, 0), new Vector3(0.13f, 0.06f, 0.13f), "Starch");
                    P(PrimitiveType.Sphere, b, new Vector3(0, 0.06f, 0), new Vector3(0.07f, 0.035f, 0.07f), "Pork");
                    P(PrimitiveType.Cylinder, b, new Vector3(0, 0.09f, 0), new Vector3(0.1f, 0.006f, 0.1f), "Sauce");
                    Scatter(b, new Vector3(0, 0.1f, 0), new Vector3(0.03f, 0, 0.03f), 4, PrimitiveType.Cube, new Vector3(0.02f, 0.004f, 0.012f), "Veg");
                }
                return true;
            }

            case "筒仔米糕":
            {
                // 蒸籠箱裡排滿小鐵筒
                var box = G("Steamer", s, new Vector3(-0.9f, T, 0.75f));
                P(PrimitiveType.Cube, box, new Vector3(0, 0.12f, 0), new Vector3(0.8f, 0.24f, 0.45f), "Steel");
                for (int i = 0; i < 15; i++)
                    P(PrimitiveType.Cylinder, box, new Vector3(-0.3f + (i % 5) * 0.15f, 0.27f, -0.13f + (i / 5) * 0.13f), new Vector3(0.09f, 0.04f, 0.09f), "Silver");
                Steam(box, new Vector3(0, 0.3f, 0), new Vector2(0.6f, 0.35f));
                for (int i = 0; i < 3; i++)
                {
                    var plate = G("RicePudding", s, new Vector3(0.3f + i * 0.45f, T, 1.0f));
                    P(PrimitiveType.Cylinder, plate, new Vector3(0, 0.01f, 0), new Vector3(0.2f, 0.01f, 0.2f), "PaperWhite");
                    P(PrimitiveType.Cylinder, plate, new Vector3(0, 0.05f, 0), new Vector3(0.09f, 0.04f, 0.09f), "Broth");   // 倒扣的油飯
                    P(PrimitiveType.Cylinder, plate, new Vector3(0, 0.092f, 0), new Vector3(0.06f, 0.008f, 0.06f), "Pork");
                    P(PrimitiveType.Cylinder, plate, new Vector3(0, 0.1f, 0), new Vector3(0.035f, 0.01f, 0.035f), "Steak");   // 香菇
                    P(PrimitiveType.Cylinder, plate, new Vector3(0, 0.012f, 0), new Vector3(0.17f, 0.004f, 0.17f), "Sauce");
                    Scatter(plate, new Vector3(0, 0.11f, 0), new Vector3(0.02f, 0, 0.02f), 3, PrimitiveType.Cube, new Vector3(0.018f, 0.004f, 0.012f), "Veg");
                }
                return true;
            }

            case "蔥肉捲":
            case "烤肉串":
            case "杏鮑菇":
            {
                var g = CharcoalGrill(s, new Vector3(-0.9f, T, 0.75f), 1.0f);
                for (int i = 0; i < 7; i++) Skewer(g, new Vector3(-0.4f + i * 0.13f, 0.235f, 0f), info.name);
                for (int i = 0; i < 3; i++) Skewer(s, new Vector3(0.4f + i * 0.4f, T + 0.03f, 1.05f), info.name);
                if (info.name == "杏鮑菇")
                    for (int i = 0; i < 2; i++)
                        P(PrimitiveType.Cylinder, s, new Vector3(1.6f + i * 0.12f, T + 0.08f, 0.75f), new Vector3(0.06f, 0.08f, 0.06f), i == 0 ? "PaperWhite" : "Sauce");
                return true;
            }

            case "豬血糕":
            {
                var box = G("Steamer", s, new Vector3(-1.0f, T, 0.75f));
                P(PrimitiveType.Cube, box, new Vector3(0, 0.12f, 0), new Vector3(0.6f, 0.24f, 0.4f), "Steel");
                for (int i = 0; i < 8; i++)
                    BloodCake(box, new Vector3(-0.22f + (i % 4) * 0.15f, 0.25f, -0.06f + (i / 4) * 0.14f), false, 90f);
                Steam(box, new Vector3(0, 0.27f, 0), new Vector2(0.45f, 0.3f));
                var peanut = G("PeanutTray", s, new Vector3(-0.25f, T, 0.75f));
                P(PrimitiveType.Cube, peanut, new Vector3(0, 0.03f, 0), new Vector3(0.35f, 0.06f, 0.3f), "Steel");
                P(PrimitiveType.Cube, peanut, new Vector3(0, 0.062f, 0), new Vector3(0.32f, 0.01f, 0.27f), "Peanut");
                for (int i = 0; i < 4; i++) BloodCake(s, new Vector3(0.5f + i * 0.3f, T + 0.02f, 1.05f), true, 0f);
                return true;
            }

            case "牛肉麵":
            {
                var pot = StockPot(s, new Vector3(-0.9f, T, 0.75f), 0.3f, 0.35f, "RedBroth");
                Scatter(pot, new Vector3(0, 0.405f, 0), new Vector3(0.18f, 0.003f, 0.18f), 10, PrimitiveType.Cube, Vector3.one * 0.05f, "Steak");
                // 煮麵網杓
                P(PrimitiveType.Cylinder, s, new Vector3(-0.35f, T + 0.25f, 0.75f), new Vector3(0.012f, 0.18f, 0.012f), "Wood", new Vector3(0, 0, -20));
                for (int i = 0; i < 3; i++)
                {
                    var b = G("BeefNoodle", s, new Vector3(0.3f + i * 0.45f, T, 1.0f));
                    Bowl(b, Vector3.zero, "RedBroth", 1.4f);
                    Scatter(b, new Vector3(0, 0.1f, 0), new Vector3(0.05f, 0.005f, 0.05f), 14, PrimitiveType.Cylinder, new Vector3(0.006f, 0.03f, 0.006f), "Noodle");
                    Scatter(b, new Vector3(0, 0.11f, 0), new Vector3(0.05f, 0.005f, 0.05f), 4, PrimitiveType.Cube, Vector3.one * 0.04f, "Steak");
                    Scatter(b, new Vector3(0.02f, 0.11f, 0.02f), new Vector3(0.03f, 0, 0.03f), 3, PrimitiveType.Sphere, new Vector3(0.05f, 0.01f, 0.03f), "Veg");
                }
                return true;
            }

            case "雞蛋仔":
            {
                // 雞蛋仔模具：上下兩片圓模，上面一顆顆泡泡
                var mold = G("EggWaffleMold", s, new Vector3(-1.0f, T, 0.72f));
                P(PrimitiveType.Cylinder, mold, new Vector3(0, 0.05f, 0), new Vector3(0.4f, 0.05f, 0.4f), "Iron");
                for (int i = 0; i < 25; i++)
                {
                    float x = -0.12f + (i % 5) * 0.06f, z = -0.12f + (i / 5) * 0.06f;
                    if (x * x + z * z < 0.025f) P(PrimitiveType.Sphere, mold, new Vector3(x, 0.105f, z), Vector3.one * 0.05f, "Fried");
                }
                P(PrimitiveType.Cylinder, mold, new Vector3(0, 0.2f, -0.18f), new Vector3(0.4f, 0.02f, 0.4f), "Iron", new Vector3(-70, 0, 0));
                P(PrimitiveType.Cylinder, mold, new Vector3(0.28f, 0.08f, 0), new Vector3(0.02f, 0.1f, 0.02f), "Wood", new Vector3(0, 0, 90));
                // 捲成甜筒狀的雞蛋仔
                for (int i = 0; i < 3; i++)
                {
                    var cone = G("EggWaffleCone", s, new Vector3(0.4f + i * 0.4f, T, 1.0f));
                    P(PrimitiveType.Cube, cone, new Vector3(0, 0.08f, 0), new Vector3(0.1f, 0.16f, 0.06f), "Paper");
                    Scatter(cone, new Vector3(0, 0.2f, 0), new Vector3(0.04f, 0.05f, 0.015f), 10, PrimitiveType.Sphere, Vector3.one * 0.04f, "Fried");
                }
                return true;
            }

            case "黑輪甜不辣":
            {
                // 長方形關東煮鍋，插著一支支串
                var pot = G("OdenPot", s, new Vector3(-0.8f, T, 0.75f));
                P(PrimitiveType.Cube, pot, new Vector3(0, 0.1f, 0), new Vector3(0.9f, 0.2f, 0.45f), "Steel");
                P(PrimitiveType.Cube, pot, new Vector3(0, 0.19f, 0), new Vector3(0.86f, 0.01f, 0.41f), "Broth");
                for (int i = 0; i < 4; i++)
                    P(PrimitiveType.Cube, pot, new Vector3(-0.22f + i * 0.15f, 0.2f, 0), new Vector3(0.01f, 0.03f, 0.41f), "Steel");   // 隔板
                string[] items = { "Tofu", "Rice", "Corn", "Pork", "Batter" };
                for (int i = 0; i < 14; i++)
                {
                    var st = G("OdenStick", pot, new Vector3(-0.38f + (i % 7) * 0.12f, 0.2f, -0.1f + (i / 7) * 0.2f));
                    P(PrimitiveType.Cylinder, st, new Vector3(0, 0.09f, -0.03f), new Vector3(0.006f, 0.1f, 0.006f), "Bamboo", new Vector3(-20, 0, 0));
                    var m = items[i % items.Length];
                    if (m == "Rice") P(PrimitiveType.Cylinder, st, new Vector3(0, 0.02f, 0), new Vector3(0.07f, 0.015f, 0.07f), "Rice");   // 白蘿蔔
                    else P(PrimitiveType.Capsule, st, new Vector3(0, 0.03f, 0), new Vector3(0.035f, 0.04f, 0.035f), m);
                }
                Steam(pot, new Vector3(0, 0.22f, 0), new Vector2(0.7f, 0.35f));
                for (int i = 0; i < 2; i++) Bowl(s, new Vector3(0.6f + i * 0.5f, T, 1.0f), i == 0 ? "BrownSauce" : "Sauce");
                return true;
            }

            case "麻糬":
            {
                // 一大團麻糬、花生粉和芝麻粉盤、做好的麻糬盒
                var dough = G("MochiDough", s, new Vector3(-1.1f, T, 0.75f));
                P(PrimitiveType.Cube, dough, new Vector3(0, 0.02f, 0), new Vector3(0.5f, 0.04f, 0.4f), "Wood");
                P(PrimitiveType.Sphere, dough, new Vector3(0, 0.08f, 0), new Vector3(0.35f, 0.12f, 0.3f), "Rice");
                foreach (var (x, m) in new[] { (-0.4f, "Peanut"), (-0.05f, "Black") })
                {
                    var tray = G("PowderTray", s, new Vector3(x, T, 0.75f));
                    P(PrimitiveType.Cube, tray, new Vector3(0, 0.025f, 0), new Vector3(0.3f, 0.05f, 0.3f), "Steel");
                    P(PrimitiveType.Cube, tray, new Vector3(0, 0.052f, 0), new Vector3(0.27f, 0.008f, 0.27f), m);
                    Scatter(tray, new Vector3(0, 0.08f, 0), new Vector3(0.08f, 0, 0.08f), 4, PrimitiveType.Sphere, Vector3.one * 0.055f, m);
                }
                for (int i = 0; i < 3; i++)
                {
                    var box = G("MochiBox", s, new Vector3(0.6f + i * 0.4f, T, 1.0f));
                    P(PrimitiveType.Cube, box, new Vector3(0, 0.02f, 0), new Vector3(0.25f, 0.04f, 0.18f), "PaperWhite");
                    for (int k = 0; k < 6; k++)
                        P(PrimitiveType.Sphere, box, new Vector3(-0.08f + (k % 3) * 0.08f, 0.06f, -0.04f + (k / 3) * 0.08f), Vector3.one * 0.06f, k % 2 == 0 ? "Peanut" : "Taro");
                }
                return true;
            }

            case "鍋貼":
            {
                var g = Griddle(s, new Vector3(-0.8f, T, 0.75f), 1.0f, 0.45f);
                for (int i = 0; i < 20; i++)
                    Potsticker(g, new Vector3(-0.38f + (i % 10) * 0.085f, 0.155f, -0.07f + (i / 10) * 0.14f));
                for (int i = 0; i < 2; i++)
                {
                    var plate = G("PotstickerPlate", s, new Vector3(0.6f + i * 0.55f, T, 1.0f));
                    P(PrimitiveType.Cube, plate, new Vector3(0, 0.01f, 0), new Vector3(0.35f, 0.02f, 0.18f), "PaperWhite");
                    for (int k = 0; k < 5; k++) Potsticker(plate, new Vector3(-0.12f + k * 0.06f, 0.035f, 0));
                }
                return true;
            }

            case "棺材板":
            {
                DeepFryer(s, new Vector3(-1.1f, T, 0.75f), 0.6f, b =>
                    P(PrimitiveType.Cube, b, new Vector3(0, 0.05f, 0), new Vector3(0.12f, 0.08f, 0.2f), "Fried"));
                for (int i = 0; i < 3; i++)
                {
                    // 炸過的厚片挖空裝濃湯，蓋子斜放在旁邊
                    var cb = G("CoffinBread", s, new Vector3(0.1f + i * 0.5f, T, 1.0f), R(-10, 10));
                    P(PrimitiveType.Cube, cb, new Vector3(0, 0.005f, 0), new Vector3(0.24f, 0.01f, 0.18f), "PaperWhite");
                    P(PrimitiveType.Cube, cb, new Vector3(0, 0.05f, 0), new Vector3(0.16f, 0.08f, 0.13f), "Fried");
                    P(PrimitiveType.Cube, cb, new Vector3(0, 0.091f, 0), new Vector3(0.12f, 0.005f, 0.09f), "Mayo");
                    Scatter(cb, new Vector3(0, 0.096f, 0), new Vector3(0.04f, 0, 0.03f), 6, PrimitiveType.Sphere, Vector3.one * 0.015f, i % 2 == 0 ? "Corn" : "Veg");
                    P(PrimitiveType.Cube, cb, new Vector3(0.05f, 0.11f, -0.06f), new Vector3(0.16f, 0.02f, 0.13f), "Fried", new Vector3(-40, 0, 0));
                }
                return true;
            }

            case "花生捲冰淇淋":
            {
                // 一大塊花生糖、刨刀、刨下來的花生糖粉
                var brittle = G("PeanutBrittle", s, new Vector3(-1.2f, T, 0.75f));
                P(PrimitiveType.Cube, brittle, new Vector3(0, 0.1f, 0), new Vector3(0.45f, 0.2f, 0.3f), "Caramel");
                Scatter(brittle, new Vector3(0, 0.2f, 0), new Vector3(0.2f, 0.005f, 0.13f), 20, PrimitiveType.Sphere, Vector3.one * 0.025f, "Peanut");
                var plane = G("Plane", brittle, new Vector3(0, 0.23f, 0));
                P(PrimitiveType.Cube, plane, Vector3.zero, new Vector3(0.25f, 0.05f, 0.08f), "Wood");
                P(PrimitiveType.Cylinder, plane, new Vector3(0, 0.05f, 0), new Vector3(0.03f, 0.04f, 0.03f), "Wood");
                // 冰淇淋桶（芋頭、鳳梨）
                for (int i = 0; i < 2; i++)
                {
                    var tub = G("IceCreamTub", s, new Vector3(-0.55f + i * 0.3f, T, 0.75f));
                    P(PrimitiveType.Cylinder, tub, new Vector3(0, 0.1f, 0), new Vector3(0.24f, 0.1f, 0.24f), "Steel");
                    P(PrimitiveType.Cylinder, tub, new Vector3(0, 0.2f, 0), new Vector3(0.22f, 0.005f, 0.22f), i == 0 ? "Taro" : "Pineapple");
                }
                // 攤開的餅皮和捲好的成品
                var open = G("OpenWrap", s, new Vector3(0.25f, T, 0.8f));
                P(PrimitiveType.Cylinder, open, new Vector3(0, 0.004f, 0), new Vector3(0.3f, 0.002f, 0.3f), "Bun");
                P(PrimitiveType.Cylinder, open, new Vector3(0, 0.008f, 0), new Vector3(0.2f, 0.004f, 0.2f), "Peanut");
                P(PrimitiveType.Sphere, open, new Vector3(-0.04f, 0.03f, 0), Vector3.one * 0.06f, "Taro");
                P(PrimitiveType.Sphere, open, new Vector3(0.04f, 0.03f, 0), Vector3.one * 0.06f, "Pineapple");
                Scatter(open, new Vector3(0, 0.05f, 0), new Vector3(0.05f, 0, 0.03f), 5, PrimitiveType.Cube, new Vector3(0.02f, 0.004f, 0.015f), "Veg");   // 香菜
                for (int i = 0; i < 2; i++)
                    P(PrimitiveType.Capsule, s, new Vector3(0.9f + i * 0.4f, T + 0.04f, 1.05f), new Vector3(0.08f, 0.1f, 0.08f), "Bun", new Vector3(0, 0, 90));
                return true;
            }

            case "東山鴨頭":
            {
                var gc = GlassCase(s, new Vector3(-0.8f, T, 0.85f), new Vector3(1.0f, 0.3f, 0.45f));
                Scatter(gc, new Vector3(-0.3f, 0.08f, 0), new Vector3(0.1f, 0.01f, 0.12f), 6, PrimitiveType.Sphere, new Vector3(0.06f, 0.05f, 0.08f), "Duck");     // 鴨頭
                Scatter(gc, new Vector3(0, 0.08f, 0), new Vector3(0.1f, 0.01f, 0.12f), 6, PrimitiveType.Capsule, new Vector3(0.035f, 0.05f, 0.035f), "Duck");  // 鴨翅
                Scatter(gc, new Vector3(0.3f, 0.07f, 0), new Vector3(0.1f, 0.01f, 0.12f), 8, PrimitiveType.Cube, new Vector3(0.05f, 0.02f, 0.05f), "Broth");      // 豆干
                DeepFryer(s, new Vector3(0.6f, T, 0.75f), 0.55f, b =>
                    Scatter(b, new Vector3(0, 0.04f, 0), new Vector3(0.06f, 0.01f, 0.1f), 5, PrimitiveType.Capsule, new Vector3(0.035f, 0.05f, 0.035f), "Duck"));
                PaperBag(s, new Vector3(1.4f, T, 1.05f), 10f, b =>
                    Scatter(b, new Vector3(0, 0.16f, 0), new Vector3(0.04f, 0.02f, 0.02f), 5, PrimitiveType.Capsule, new Vector3(0.03f, 0.04f, 0.03f), "Duck"));
                return true;
            }

            case "蝦捲":
            {
                DeepFryer(s, new Vector3(-1.0f, T, 0.75f), 0.7f, b =>
                {
                    for (int i = 0; i < 4; i++)
                        P(PrimitiveType.Capsule, b, new Vector3(-0.07f + i * 0.045f, 0.035f, 0), new Vector3(0.035f, 0.08f, 0.035f), "Fried", new Vector3(90, 0, 0));
                });
                for (int i = 0; i < 3; i++)
                {
                    var plate = G("ShrimpRollPlate", s, new Vector3(0.3f + i * 0.45f, T, 1.0f));
                    P(PrimitiveType.Cylinder, plate, new Vector3(0, 0.01f, 0), new Vector3(0.25f, 0.01f, 0.25f), "PaperWhite");
                    for (int k = 0; k < 4; k++)
                        P(PrimitiveType.Capsule, plate, new Vector3(-0.06f + k * 0.04f, 0.035f, 0), new Vector3(0.035f, 0.07f, 0.035f), "Fried", new Vector3(90, 0, 0));
                    P(PrimitiveType.Sphere, plate, new Vector3(0.07f, 0.025f, 0.06f), new Vector3(0.04f, 0.02f, 0.04f), "Veg");   // 芥末
                    P(PrimitiveType.Cube, plate, new Vector3(-0.07f, 0.02f, 0.07f), new Vector3(0.04f, 0.015f, 0.03f), "Pineapple");   // 醃薑
                }
                return true;
            }

            case "滷肉飯":
            {
                // 大電鍋、滷肉鍋、一碗碗滷肉飯
                var cooker = G("RiceCooker", s, new Vector3(-1.4f, T, 0.75f));
                P(PrimitiveType.Cylinder, cooker, new Vector3(0, 0.15f, 0), new Vector3(0.38f, 0.15f, 0.38f), "PaperWhite");
                P(PrimitiveType.Sphere, cooker, new Vector3(0, 0.3f, 0), new Vector3(0.38f, 0.1f, 0.38f), "PaperWhite");
                P(PrimitiveType.Cube, cooker, new Vector3(0, 0.12f, 0.19f), new Vector3(0.08f, 0.05f, 0.02f), "Sauce");
                var pot = StockPot(s, new Vector3(-0.65f, T, 0.75f), 0.22f, 0.22f, "Broth");
                Scatter(pot, new Vector3(0, 0.275f, 0), new Vector3(0.12f, 0.003f, 0.12f), 18, PrimitiveType.Cube, Vector3.one * 0.025f, "Pork");
                for (int i = 0; i < 4; i++)
                {
                    var b = G("PorkRice", s, new Vector3(0.1f + i * 0.4f, T, 1.0f));
                    Bowl(b, Vector3.zero, "Rice");
                    P(PrimitiveType.Sphere, b, new Vector3(0, 0.075f, 0), new Vector3(0.13f, 0.04f, 0.13f), "Rice");
                    Scatter(b, new Vector3(0, 0.095f, 0), new Vector3(0.035f, 0.003f, 0.035f), 10, PrimitiveType.Cube, Vector3.one * 0.02f, "Pork");
                    P(PrimitiveType.Cube, b, new Vector3(0.04f, 0.09f, 0.03f), new Vector3(0.03f, 0.008f, 0.02f), "Pineapple");   // 黃蘿蔔
                }
                return true;
            }

            case "龍鬚糖":
            {
                // 撒滿麵粉的木盤上，拉成一絲一絲的糖
                var board = G("CandyBoard", s, new Vector3(-0.9f, T, 0.75f));
                P(PrimitiveType.Cube, board, new Vector3(0, 0.02f, 0), new Vector3(0.7f, 0.04f, 0.45f), "Wood");
                P(PrimitiveType.Cube, board, new Vector3(0, 0.042f, 0), new Vector3(0.66f, 0.004f, 0.41f), "Rice");
                var loop = G("SugarLoop", board, new Vector3(0, 0.08f, 0));
                for (int k = 0; k < 20; k++)
                {
                    float a = k * Mathf.PI * 2f / 20f;
                    P(PrimitiveType.Cube, loop, new Vector3(Mathf.Cos(a) * 0.15f, 0, Mathf.Sin(a) * 0.12f), new Vector3(0.05f, 0.03f, 0.03f), "Rice", new Vector3(0, -a * Mathf.Rad2Deg + 90f, 0));
                }
                for (int i = 0; i < 3; i++)
                {
                    var box = G("CandyBox", s, new Vector3(0.4f + i * 0.4f, T, 1.0f));
                    P(PrimitiveType.Cube, box, new Vector3(0, 0.02f, 0), new Vector3(0.25f, 0.04f, 0.15f), "Gold");
                    for (int k = 0; k < 4; k++)
                        P(PrimitiveType.Capsule, box, new Vector3(-0.08f + k * 0.055f, 0.06f, 0), new Vector3(0.045f, 0.035f, 0.045f), "Rice", new Vector3(90, 0, 0));
                }
                return true;
            }

            case "仙草粉圓冰":
            {
                var jelly = G("GrassJelly", s, new Vector3(-1.2f, T, 0.75f));
                P(PrimitiveType.Cube, jelly, new Vector3(0, 0.02f, 0), new Vector3(0.4f, 0.04f, 0.3f), "Steel");
                P(PrimitiveType.Cube, jelly, new Vector3(0, 0.1f, 0), new Vector3(0.35f, 0.12f, 0.25f), "GrassJelly");
                var tapioca = G("Tapioca", s, new Vector3(-0.65f, T, 0.75f));
                P(PrimitiveType.Cylinder, tapioca, new Vector3(0, 0.08f, 0), new Vector3(0.25f, 0.08f, 0.25f), "Steel");
                Scatter(tapioca, new Vector3(0, 0.165f, 0), new Vector3(0.08f, 0.005f, 0.08f), 25, PrimitiveType.Sphere, Vector3.one * 0.025f, "Pearl");
                for (int i = 0; i < 3; i++)
                {
                    var b = G("JellyIce", s, new Vector3(0.1f + i * 0.45f, T, 1.0f));
                    Bowl(b, Vector3.zero, "Syrup", 1.3f);
                    P(PrimitiveType.Sphere, b, new Vector3(0, 0.09f, 0), new Vector3(0.17f, 0.1f, 0.17f), "Snow");
                    Scatter(b, new Vector3(0, 0.13f, 0), new Vector3(0.05f, 0.02f, 0.05f), 6, PrimitiveType.Cube, Vector3.one * 0.035f, "GrassJelly");
                    Scatter(b, new Vector3(0, 0.14f, 0), new Vector3(0.05f, 0.02f, 0.05f), 8, PrimitiveType.Sphere, Vector3.one * 0.02f, "Pearl");
                }
                return true;
            }

            case "石頭烤地瓜":
            {
                // 大鍋裡鋪滿燒熱的石頭，地瓜埋在裡面
                var pot = G("StoneWok", s, new Vector3(-0.9f, T, 0.75f));
                P(PrimitiveType.Cylinder, pot, new Vector3(0, 0.1f, 0), new Vector3(0.8f, 0.1f, 0.8f), "Iron");
                Scatter(pot, new Vector3(0, 0.2f, 0), new Vector3(0.3f, 0.01f, 0.3f), 60, PrimitiveType.Sphere, new Vector3(0.05f, 0.035f, 0.045f), "Stone");
                for (int i = 0; i < 6; i++)
                    P(PrimitiveType.Capsule, pot, new Vector3(R(-0.25f, 0.25f), 0.22f, R(-0.25f, 0.25f)), new Vector3(0.07f, 0.1f, 0.07f), "SweetPotato", new Vector3(90, R(0, 180), 0));
                PointLight(pot, new Vector3(0, 0.4f, 0.1f), new Color(1f, 0.45f, 0.15f), 0.6f, 1.2f);
                Steam(pot, new Vector3(0, 0.25f, 0), new Vector2(0.5f, 0.5f));
                for (int i = 0; i < 2; i++)
                    PaperBag(s, new Vector3(0.5f + i * 0.5f, T, 1.05f), R(-10, 10), b =>
                    {
                        P(PrimitiveType.Capsule, b, new Vector3(0, 0.17f, 0), new Vector3(0.07f, 0.08f, 0.07f), "SweetPotato");
                        P(PrimitiveType.Sphere, b, new Vector3(0, 0.22f, 0.02f), new Vector3(0.05f, 0.03f, 0.03f), "Mango");   // 剝開露出的金黃地瓜
                    });
                return true;
            }

            case "青蛙下蛋":
            {
                // 大玻璃罐裡的粉圓糖水，旁邊有青蛙招牌
                for (int i = 0; i < 2; i++)
                {
                    var jar = G("FrogEggJar", s, new Vector3(-1.4f + i * 0.4f, T, 0.7f));
                    P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.18f, 0), new Vector3(0.26f, 0.18f, 0.26f), "Syrup");
                    Scatter(jar, new Vector3(0, 0.12f, 0), new Vector3(0.08f, 0.1f, 0.08f), 30, PrimitiveType.Sphere, Vector3.one * 0.025f, "Pearl");
                    P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.19f, 0), new Vector3(0.28f, 0.19f, 0.28f), "Cup");
                    P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.39f, 0), new Vector3(0.24f, 0.015f, 0.24f), "Veg");
                }
                // 綠色青蛙吉祥物
                var frog = G("Frog", s, new Vector3(-0.4f, T, 0.75f));
                P(PrimitiveType.Sphere, frog, new Vector3(0, 0.1f, 0), new Vector3(0.25f, 0.18f, 0.22f), "Veg");
                foreach (var x in new[] { -0.07f, 0.07f })
                {
                    P(PrimitiveType.Sphere, frog, new Vector3(x, 0.2f, 0.05f), Vector3.one * 0.07f, "White");
                    P(PrimitiveType.Sphere, frog, new Vector3(x, 0.205f, 0.08f), Vector3.one * 0.035f, "Black");
                }
                P(PrimitiveType.Cube, frog, new Vector3(0, 0.12f, 0.11f), new Vector3(0.1f, 0.01f, 0.01f), "Sauce");
                for (int i = 0; i < 4; i++) DrinkCup(s, new Vector3(0.4f + i * 0.28f, T, 1.05f), "Syrup", true);
                return true;
            }
        }
        return false;
    }

    static void Skewer(Transform parent, Vector3 pos, string kind)
    {
        var sk = G("Skewer", parent, pos);
        P(PrimitiveType.Cylinder, sk, new Vector3(0, 0, -0.04f), new Vector3(0.006f, 0.15f, 0.006f), "Bamboo", new Vector3(90, 0, 0));
        switch (kind)
        {
            case "蔥肉捲":
                for (int i = 0; i < 3; i++)
                {
                    P(PrimitiveType.Cylinder, sk, new Vector3(0, 0, -0.06f + i * 0.06f), new Vector3(0.05f, 0.025f, 0.05f), "Pork", new Vector3(90, 0, 0));
                    P(PrimitiveType.Cylinder, sk, new Vector3(0, 0, -0.06f + i * 0.06f), new Vector3(0.025f, 0.027f, 0.025f), "Veg", new Vector3(90, 0, 0));
                }
                break;
            case "杏鮑菇":
                for (int i = 0; i < 3; i++)
                {
                    P(PrimitiveType.Cylinder, sk, new Vector3(0, 0, -0.06f + i * 0.06f), new Vector3(0.05f, 0.022f, 0.05f), "Mushroom", new Vector3(90, 0, 0));
                    P(PrimitiveType.Cube, sk, new Vector3(0, 0.026f, -0.06f + i * 0.06f), new Vector3(0.04f, 0.003f, 0.006f), "GrillMark");
                }
                break;
            default:
                for (int i = 0; i < 4; i++)
                    P(PrimitiveType.Cube, sk, new Vector3(0, 0, -0.07f + i * 0.045f), Vector3.one * 0.038f, i % 3 == 2 ? "Veg" : "Pork", new Vector3(0, R(0, 30), 0));
                break;
        }
    }

    static void BloodCake(Transform parent, Vector3 pos, bool coated, float yaw)
    {
        var c = G("BloodCake", parent, pos, yaw);
        P(PrimitiveType.Cube, c, Vector3.zero, new Vector3(0.05f, 0.03f, 0.12f), coated ? "Peanut" : "BloodCake");
        P(PrimitiveType.Cylinder, c, new Vector3(0, 0, -0.12f), new Vector3(0.006f, 0.08f, 0.006f), "Bamboo", new Vector3(90, 0, 0));
        if (coated) Scatter(c, new Vector3(0, 0.018f, 0), new Vector3(0.015f, 0, 0.04f), 4, PrimitiveType.Cube, new Vector3(0.015f, 0.004f, 0.01f), "Veg");
    }

    static void Potsticker(Transform parent, Vector3 pos)
    {
        var p = G("Potsticker", parent, pos);
        P(PrimitiveType.Capsule, p, Vector3.zero, new Vector3(0.05f, 0.05f, 0.035f), "Bun", new Vector3(90, 0, 90));
        P(PrimitiveType.Cube, p, new Vector3(0, -0.015f, 0), new Vector3(0.09f, 0.006f, 0.04f), "Fried");
    }

    // ---------- 老街商品與手藝 ----------

    static void BuildStreetBGoods(Transform s, StallInfo info)
    {
        switch (info.name)
        {
            case "古早味柑仔店": Kamazuo(s); break;
            case "捏麵人": DoughFigures(s); break;
            case "畫糖人": SugarPainting(s); break;
            case "人像素描": Portrait(s); break;
            case "草編童玩": GrassWeaving(s); break;
            case "襪子專賣": Socks(s); break;
            case "寵物用品": PetShop(s); break;
            case "公仔扭蛋": Gacha(s); break;
            case "手工香皂": Soap(s); break;
            default: Counter(s); break;
        }
    }

    // 古早味柑仔店：木頭櫃、玻璃糖果罐、彈珠汽水箱、掛在牆上的零食
    static void Kamazuo(Transform s)
    {
        Counter(s);
        // 櫃台上一排圓肚玻璃罐，裝著五顏六色的糖果
        string[] candy = { "Strawberry", "Lemon", "Plush3", "Veg", "Pink", "Mango" };
        for (int i = 0; i < 6; i++)
        {
            var jar = G("CandyJar", s, new Vector3(-1.75f + i * 0.42f, T, 0.75f));
            Scatter(jar, new Vector3(0, 0.1f, 0), new Vector3(0.07f, 0.07f, 0.07f), 18, PrimitiveType.Sphere, Vector3.one * 0.035f, candy[i]);
            P(PrimitiveType.Sphere, jar, new Vector3(0, 0.12f, 0), new Vector3(0.24f, 0.26f, 0.24f), "Cup");
            P(PrimitiveType.Cylinder, jar, new Vector3(0, 0.27f, 0), new Vector3(0.14f, 0.03f, 0.14f), "Shirt3");   // 紅色蓋子
        }
        // 彈珠汽水：藍綠色玻璃瓶，瓶頸有一顆彈珠，放在塑膠箱裡
        var crate = G("SodaCrate", s, new Vector3(0.9f, T, 1.0f));
        P(PrimitiveType.Cube, crate, new Vector3(0, 0.06f, 0), new Vector3(0.5f, 0.12f, 0.3f), "Shirt2");
        for (int i = 0; i < 6; i++)
        {
            var b = G("MarbleSoda", crate, new Vector3(-0.17f + (i % 3) * 0.17f, 0.05f, -0.07f + (i / 3) * 0.14f));
            P(PrimitiveType.Cylinder, b, new Vector3(0, 0.12f, 0), new Vector3(0.07f, 0.1f, 0.07f), "Ice");
            P(PrimitiveType.Cylinder, b, new Vector3(0, 0.25f, 0), new Vector3(0.035f, 0.04f, 0.035f), "Ice");
            P(PrimitiveType.Sphere, b, new Vector3(0, 0.25f, 0), Vector3.one * 0.03f, "Bubble");
            P(PrimitiveType.Cylinder, b, new Vector3(0, 0.3f, 0), new Vector3(0.04f, 0.01f, 0.04f), i % 2 == 0 ? "Shirt3" : "Shirt2");
        }
        // 麥芽餅：方形蘇打餅夾琥珀色的麥芽糖
        for (int i = 0; i < 4; i++)
        {
            var m = G("MaltoseCracker", s, new Vector3(1.55f + (i % 2) * 0.16f, T + 0.01f + (i / 2) * 0.05f, 0.85f), R(-10, 10));
            P(PrimitiveType.Cube, m, new Vector3(0, 0, 0), new Vector3(0.12f, 0.012f, 0.12f), "Fried");
            P(PrimitiveType.Cube, m, new Vector3(0, 0.015f, 0), new Vector3(0.09f, 0.015f, 0.09f), "Caramel");
            P(PrimitiveType.Cube, m, new Vector3(0, 0.03f, 0), new Vector3(0.12f, 0.012f, 0.12f), "Fried");
        }
        // 背牆的木頭貨架，擺滿古早味零食包和鐵罐
        for (int r = 0; r < 3; r++)
        {
            P(PrimitiveType.Cube, s, new Vector3(0, 1.2f + r * 0.45f, -1.2f), new Vector3(4.0f, 0.04f, 0.4f), "DarkWood");
            for (int c = 0; c < 10; c++)
            {
                string m = Colors4[(c + r * 3) % Colors4.Length];
                if ((c + r) % 3 == 0)
                    P(PrimitiveType.Cylinder, s, new Vector3(-1.8f + c * 0.4f, 1.33f + r * 0.45f, -1.2f), new Vector3(0.16f, 0.11f, 0.16f), m);   // 鐵罐
                else
                    P(PrimitiveType.Cube, s, new Vector3(-1.8f + c * 0.4f, 1.36f + r * 0.45f, -1.15f), new Vector3(0.24f, 0.28f, 0.06f), m, new Vector3(-8, 0, 0));   // 零食包
            }
        }
        // 屋簷下掛著一串串的零食
        for (int i = 0; i < 6; i++)
        {
            var str = G("HangingSnacks", s, new Vector3(-1.9f + i * 0.75f, 2.4f, 1.15f));
            P(PrimitiveType.Cylinder, str, new Vector3(0, -0.2f, 0), new Vector3(0.006f, 0.2f, 0.006f), "Pole");
            for (int k = 0; k < 3; k++)
                P(PrimitiveType.Cube, str, new Vector3(0, -0.15f - k * 0.17f, 0), new Vector3(0.14f, 0.15f, 0.03f), Colors4[(i + k) % Colors4.Length]);
        }
    }

    static void DoughFigures(Transform s)
    {
        Counter(s);
        // 保麗龍上插滿捏好的小人偶（頭、身體、衣服配色）
        var foam = G("FigureStand", s, new Vector3(-0.6f, T, 0.85f));
        P(PrimitiveType.Cube, foam, new Vector3(0, 0.08f, 0), new Vector3(1.2f, 0.16f, 0.3f), "PaperWhite");
        for (int i = 0; i < 10; i++)
        {
            var fig = G("DoughFigure", foam, new Vector3(-0.5f + i * 0.11f, 0.16f, (i % 2) * 0.08f - 0.04f));
            P(PrimitiveType.Cylinder, fig, new Vector3(0, 0.08f, 0), new Vector3(0.006f, 0.08f, 0.006f), "Bamboo");
            P(PrimitiveType.Capsule, fig, new Vector3(0, 0.2f, 0), new Vector3(0.05f, 0.045f, 0.04f), Colors4[i % Colors4.Length]);
            P(PrimitiveType.Sphere, fig, new Vector3(0, 0.27f, 0), Vector3.one * 0.045f, "Batter");
            P(PrimitiveType.Sphere, fig, new Vector3(0, 0.29f, 0), new Vector3(0.05f, 0.025f, 0.05f), i % 3 == 0 ? "Black" : Colors4[(i + 3) % Colors4.Length]);
        }
        // 彩色麵團和工具
        string[] doughs = { "Shirt3", "Shirt4", "Shirt2", "Veg", "Pink", "Shirt1" };
        for (int i = 0; i < 6; i++)
            P(PrimitiveType.Sphere, s, new Vector3(0.4f + i * 0.15f, T + 0.03f, 1.0f), new Vector3(0.1f, 0.06f, 0.1f), doughs[i]);
        P(PrimitiveType.Cylinder, s, new Vector3(1.5f, T + 0.01f, 0.8f), new Vector3(0.01f, 0.08f, 0.01f), "Silver", new Vector3(0, 0, 90));
    }

    static void SugarPainting(Transform s)
    {
        Counter(s);
        // 大理石板上畫好的糖畫（龍、蝴蝶），旁邊熬糖的小鍋和轉盤
        var slab = G("MarbleSlab", s, new Vector3(-0.8f, T, 0.8f));
        P(PrimitiveType.Cube, slab, new Vector3(0, 0.02f, 0), new Vector3(0.8f, 0.04f, 0.45f), "White");
        var dragon = G("SugarDragon", slab, new Vector3(-0.15f, 0.045f, 0));
        for (int k = 0; k < 14; k++)
        {
            float t = k / 13f;
            P(PrimitiveType.Cube, dragon, new Vector3(Mathf.Lerp(-0.15f, 0.15f, t), 0, Mathf.Sin(t * Mathf.PI * 2.5f) * 0.08f), new Vector3(0.035f, 0.006f, 0.012f), "Caramel",
                new Vector3(0, Mathf.Cos(t * Mathf.PI * 2.5f) * 50f, 0));
        }
        var fly = G("SugarButterfly", slab, new Vector3(0.22f, 0.045f, 0));
        foreach (var x in new[] { -0.05f, 0.05f })
            P(PrimitiveType.Cylinder, fly, new Vector3(x, 0, 0), new Vector3(0.09f, 0.003f, 0.11f), "Caramel");
        StockPot(s, new Vector3(0.2f, T, 0.75f), 0.1f, 0.1f, "Caramel");
        // 轉盤：轉到什麼就畫什麼
        var wheel = G("SpinWheel", s, new Vector3(1.1f, T, 0.8f));
        P(PrimitiveType.Cylinder, wheel, new Vector3(0, 0.01f, 0), new Vector3(0.5f, 0.01f, 0.5f), "Wood");
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI * 2f / 12f;
            P(PrimitiveType.Cube, wheel, new Vector3(Mathf.Cos(a) * 0.12f, 0.022f, Mathf.Sin(a) * 0.12f), new Vector3(0.22f, 0.004f, 0.01f), "Sauce", new Vector3(0, -a * Mathf.Rad2Deg, 0));
        }
        P(PrimitiveType.Cube, wheel, new Vector3(0.06f, 0.035f, 0), new Vector3(0.15f, 0.01f, 0.015f), "Gold");
    }

    static void Portrait(Transform s)
    {
        // 畫架、畫布上的肖像草稿、給客人坐的椅子，背牆掛著範例
        var easel = G("Easel", s, new Vector3(0.3f, 0f, 0.4f), 180f);
        foreach (var x in new[] { -0.3f, 0.3f })
            P(PrimitiveType.Cube, easel, new Vector3(x, 0.8f, 0), new Vector3(0.04f, 1.6f, 0.04f), "Wood", new Vector3(10, 0, x > 0 ? -5 : 5));
        P(PrimitiveType.Cube, easel, new Vector3(0, 1.25f, -0.05f), new Vector3(0.6f, 0.8f, 0.02f), "Canvas");
        var face = G("Sketch", easel, new Vector3(0, 1.3f, -0.065f));
        for (int k = 0; k < 16; k++)
        {
            float a = k * Mathf.PI * 2f / 16f;
            P(PrimitiveType.Cube, face, new Vector3(Mathf.Cos(a) * 0.13f, Mathf.Sin(a) * 0.17f, 0), new Vector3(0.05f, 0.006f, 0.003f), "Pencil", new Vector3(0, 0, a * Mathf.Rad2Deg + 90f));
        }
        foreach (var x in new[] { -0.05f, 0.05f })
            P(PrimitiveType.Cube, face, new Vector3(x, 0.03f, 0), new Vector3(0.035f, 0.008f, 0.003f), "Pencil");
        P(PrimitiveType.Cube, face, new Vector3(0, -0.07f, 0), new Vector3(0.06f, 0.006f, 0.003f), "Pencil");
        // 椅子
        foreach (var x in new[] { -0.9f })
        {
            var chair = G("Stool", s, new Vector3(x, 0f, 1.0f));
            P(PrimitiveType.Cylinder, chair, new Vector3(0, 0.45f, 0), new Vector3(0.35f, 0.02f, 0.35f), "Wood");
            P(PrimitiveType.Cylinder, chair, new Vector3(0, 0.22f, 0), new Vector3(0.05f, 0.22f, 0.05f), "Wood");
        }
        // 範例畫
        for (int i = 0; i < 4; i++)
        {
            var frame = G("SampleArt", s, new Vector3(-1.5f + i * 1.0f, 1.8f, -1.36f));
            P(PrimitiveType.Cube, frame, Vector3.zero, new Vector3(0.6f, 0.75f, 0.03f), "Wood");
            P(PrimitiveType.Cube, frame, new Vector3(0, 0, 0.02f), new Vector3(0.52f, 0.67f, 0.01f), "Canvas");
            P(PrimitiveType.Cylinder, frame, new Vector3(0, 0.05f, 0.03f), new Vector3(0.25f, 0.003f, 0.3f), "Pencil", new Vector3(90, 0, 0));
            P(PrimitiveType.Cylinder, frame, new Vector3(0, 0.05f, 0.033f), new Vector3(0.23f, 0.003f, 0.28f), "Canvas", new Vector3(90, 0, 0));
        }
    }

    static void GrassWeaving(Transform s)
    {
        Counter(s);
        // 用葉子編的蚱蜢、蝴蝶，掛在架子上
        P(PrimitiveType.Cube, s, new Vector3(0, 2.0f, -1.0f), new Vector3(3.6f, 0.04f, 0.04f), "Bamboo");
        for (int i = 0; i < 9; i++)
        {
            var h = G("Grasshopper", s, new Vector3(-1.6f + i * 0.4f, 1.75f, -1.0f));
            P(PrimitiveType.Cylinder, h, new Vector3(0, 0.15f, 0), new Vector3(0.004f, 0.1f, 0.004f), "Bamboo");
            Grasshopper(h, Vector3.zero);
        }
        for (int i = 0; i < 4; i++) Grasshopper(s, new Vector3(-1.2f + i * 0.35f, T + 0.03f, 1.0f));
        // 一捆捆的葉子
        for (int i = 0; i < 2; i++)
        {
            var bundle = G("LeafBundle", s, new Vector3(0.8f + i * 0.5f, T, 0.85f));
            for (int k = 0; k < 10; k++)
                P(PrimitiveType.Cube, bundle, new Vector3(R(-0.04f, 0.04f), 0.2f, R(-0.04f, 0.04f)), new Vector3(0.02f, 0.4f, 0.003f), "Leaf", new Vector3(R(-10, 10), R(0, 180), R(-10, 10)));
        }
    }

    static void Grasshopper(Transform parent, Vector3 pos)
    {
        var g = G("WovenGrasshopper", parent, pos, 30f);
        P(PrimitiveType.Capsule, g, Vector3.zero, new Vector3(0.04f, 0.08f, 0.04f), "Leaf", new Vector3(90, 0, 0));
        P(PrimitiveType.Sphere, g, new Vector3(0, 0.01f, 0.08f), Vector3.one * 0.04f, "Leaf");
        foreach (var x in new[] { -0.03f, 0.03f })
        {
            P(PrimitiveType.Cube, g, new Vector3(x, 0.03f, -0.03f), new Vector3(0.006f, 0.006f, 0.1f), "Leaf", new Vector3(-30, 0, 0));
            P(PrimitiveType.Cube, g, new Vector3(x * 0.6f, 0.03f, 0.12f), new Vector3(0.003f, 0.003f, 0.08f), "Leaf", new Vector3(-20, x > 0 ? 15 : -15, 0));
        }
    }

    static void Socks(Transform s)
    {
        Counter(s);
        Pegboard(s);
        // 一雙雙 L 形的襪子掛滿牆
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 12; c++)
            {
                var sock = G("Sock", s, new Vector3(-1.6f + c * 0.29f, 1.35f + r * 0.4f, -1.3f));
                string m = Colors4[(c + r * 5) % Colors4.Length];
                P(PrimitiveType.Cube, sock, new Vector3(0, 0.05f, 0), new Vector3(0.08f, 0.2f, 0.02f), m);
                P(PrimitiveType.Capsule, sock, new Vector3(0.035f, -0.06f, 0), new Vector3(0.07f, 0.06f, 0.02f), m, new Vector3(0, 0, 90));
                P(PrimitiveType.Cube, sock, new Vector3(0, 0.13f, 0.003f), new Vector3(0.082f, 0.03f, 0.02f), "Shirt1");
            }
        for (int i = 0; i < 6; i++)
        {
            var pair = G("SockPair", s, new Vector3(-1.4f + i * 0.5f, T + 0.01f, 1.0f), R(-15, 15));
            P(PrimitiveType.Cube, pair, Vector3.zero, new Vector3(0.12f, 0.02f, 0.22f), Colors4[i % Colors4.Length]);
            P(PrimitiveType.Cube, pair, new Vector3(0, 0.012f, 0.05f), new Vector3(0.08f, 0.004f, 0.05f), "PaperWhite");
        }
    }

    static void PetShop(Transform s)
    {
        Counter(s);
        // 寵物窩、骨頭玩具、項圈
        for (int i = 0; i < 3; i++)
        {
            var bed = G("PetBed", s, new Vector3(-1.4f + i * 0.6f, T, 0.85f));
            P(PrimitiveType.Cylinder, bed, new Vector3(0, 0.05f, 0), new Vector3(0.45f, 0.05f, 0.35f), Colors4[i + 1]);
            P(PrimitiveType.Cylinder, bed, new Vector3(0, 0.07f, 0), new Vector3(0.35f, 0.03f, 0.26f), "Shirt1");
        }
        for (int i = 0; i < 4; i++)
        {
            var bone = G("BoneToy", s, new Vector3(0.5f + i * 0.35f, T + 0.03f, 1.0f), R(0, 60));
            P(PrimitiveType.Cylinder, bone, Vector3.zero, new Vector3(0.03f, 0.06f, 0.03f), "Shirt1", new Vector3(0, 0, 90));
            foreach (var x in new[] { -0.065f, 0.065f })
                foreach (var z in new[] { -0.015f, 0.015f })
                    P(PrimitiveType.Sphere, bone, new Vector3(x, 0, z), Vector3.one * 0.035f, "Shirt1");
        }
        Pegboard(s);
        for (int i = 0; i < 8; i++)
        {
            var collar = G("Collar", s, new Vector3(-1.5f + i * 0.43f, 1.75f, -1.3f));
            for (int k = 0; k < 12; k++)
            {
                float a = k * Mathf.PI * 2f / 12f;
                P(PrimitiveType.Cube, collar, new Vector3(Mathf.Cos(a) * 0.08f, Mathf.Sin(a) * 0.08f, 0), new Vector3(0.045f, 0.015f, 0.02f), Colors4[i % Colors4.Length],
                    new Vector3(0, 0, a * Mathf.Rad2Deg + 90f));
            }
            P(PrimitiveType.Sphere, collar, new Vector3(0, -0.1f, 0.01f), Vector3.one * 0.03f, "Gold");   // 小鈴鐺
        }
    }

    static void Gacha(Transform s)
    {
        Counter(s);
        // 兩台扭蛋機：透明圓頂裡裝滿彩色扭蛋
        for (int i = 0; i < 2; i++)
        {
            var m = G("GachaMachine", s, new Vector3(-1.5f + i * 0.6f, 0f, 0.3f));
            P(PrimitiveType.Cube, m, new Vector3(0, 0.55f, 0), new Vector3(0.45f, 1.1f, 0.4f), i == 0 ? "Shirt3" : "Shirt2");
            P(PrimitiveType.Cylinder, m, new Vector3(0, 0.75f, 0.21f), new Vector3(0.12f, 0.01f, 0.12f), "Silver", new Vector3(90, 0, 0));
            Scatter(m, new Vector3(0, 1.35f, 0), new Vector3(0.1f, 0.1f, 0.1f), 20, PrimitiveType.Sphere, Vector3.one * 0.07f, "Plush1");
            Scatter(m, new Vector3(0, 1.35f, 0), new Vector3(0.1f, 0.1f, 0.1f), 15, PrimitiveType.Sphere, Vector3.one * 0.07f, "Plush4");
            P(PrimitiveType.Sphere, m, new Vector3(0, 1.35f, 0), Vector3.one * 0.42f, "Cup");
        }
        // 架上的公仔：用小一號的角色模型
        for (int r = 0; r < 2; r++)
        {
            P(PrimitiveType.Cube, s, new Vector3(0.6f, 1.35f + r * 0.45f, -1.25f), new Vector3(2.2f, 0.03f, 0.3f), "Wood");
            for (int c = 0; c < 7; c++)
            {
                var fig = Toy(s, new Vector3(-0.3f + c * 0.3f, 1.37f + r * 0.45f, -1.25f), 0f);
                fig.transform.localScale = Vector3.one * 0.12f;
            }
        }
    }

    static void Soap(Transform s)
    {
        Counter(s);
        // 一塊塊粉彩色的手工香皂疊起來，綁著麻繩
        string[] colors = { "Plush1", "Plush3", "Plush4", "Guava", "Taro", "Shirt1" };
        for (int i = 0; i < 6; i++)
            for (int k = 0; k < 3; k++)
            {
                var soap = G("SoapBar", s, new Vector3(-1.5f + i * 0.4f, T + k * 0.055f, 0.95f), R(-8, 8));
                P(PrimitiveType.Cube, soap, new Vector3(0, 0.025f, 0), new Vector3(0.14f, 0.05f, 0.09f), colors[i]);
                if (k == 2) P(PrimitiveType.Cube, soap, new Vector3(0, 0.025f, 0), new Vector3(0.02f, 0.052f, 0.092f), "Paper");
            }
        // 竹籃
        for (int i = 0; i < 2; i++)
        {
            var basket = G("Basket", s, new Vector3(1.0f + i * 0.5f, T, 0.8f));
            P(PrimitiveType.Cylinder, basket, new Vector3(0, 0.06f, 0), new Vector3(0.35f, 0.06f, 0.35f), "Bamboo");
            Scatter(basket, new Vector3(0, 0.13f, 0), new Vector3(0.1f, 0.01f, 0.1f), 6, PrimitiveType.Cube, new Vector3(0.1f, 0.04f, 0.07f), colors[i * 2]);
        }
    }

    // ---------- 公共設施 ----------

    static void BuildFacility(Transform s, StallInfo info, Quaternion facingStreet)
    {
        switch (info.facility)
        {
            case FacilityType.Dining:
                // 圓桌加塑膠椅，桌上有面紙和筷子筒
                for (int i = 0; i < 2; i++)
                {
                    var t = G("DiningTable", s, new Vector3(-1.2f + i * 2.2f, 0f, 0.1f));
                    P(PrimitiveType.Cylinder, t, new Vector3(0, 0.72f, 0), new Vector3(0.9f, 0.02f, 0.9f), "Shirt1");
                    P(PrimitiveType.Cylinder, t, new Vector3(0, 0.36f, 0), new Vector3(0.06f, 0.36f, 0.06f), "Steel");
                    P(PrimitiveType.Cube, t, new Vector3(-0.15f, 0.78f, 0), new Vector3(0.12f, 0.08f, 0.08f), "Shirt2");   // 面紙
                    P(PrimitiveType.Cylinder, t, new Vector3(0.15f, 0.8f, 0), new Vector3(0.06f, 0.07f, 0.06f), "Bamboo");   // 筷子筒
                    for (int k = 0; k < 4; k++)
                    {
                        float a = k * Mathf.PI / 2f + 0.4f;
                        var chair = G("PlasticStool", t, new Vector3(Mathf.Cos(a) * 0.65f, 0f, Mathf.Sin(a) * 0.65f));
                        P(PrimitiveType.Cylinder, chair, new Vector3(0, 0.22f, 0), new Vector3(0.3f, 0.22f, 0.3f), k % 2 == 0 ? "Shirt3" : "Shirt2");
                    }
                }
                break;

            case FacilityType.Temple:
            {
                // 小廟：紅柱、綠色屋頂、香爐冒煙、兩盞燈籠
                var t = G("Temple", s, new Vector3(0, 0, -0.4f));
                P(PrimitiveType.Cube, t, new Vector3(0, 0.15f, 0), new Vector3(3.6f, 0.3f, 2.0f), "Stone");
                P(PrimitiveType.Cube, t, new Vector3(0, 1.4f, -0.9f), new Vector3(3.4f, 2.2f, 0.2f), "Brick");
                foreach (var x in new[] { -1.5f, -0.5f, 0.5f, 1.5f })
                    P(PrimitiveType.Cylinder, t, new Vector3(x, 1.3f, 0.7f), new Vector3(0.18f, 1.0f, 0.18f), "GateRed");
                P(PrimitiveType.Cube, t, new Vector3(0, 2.45f, -0.1f), new Vector3(4.0f, 0.15f, 2.2f), "RoofTile");
                P(PrimitiveType.Cube, t, new Vector3(0, 2.62f, -0.1f), new Vector3(3.4f, 0.2f, 1.6f), "RoofTile");
                foreach (var x in new[] { -2.0f, 2.0f })
                    P(PrimitiveType.Cube, t, new Vector3(x, 2.6f, 0.9f), new Vector3(0.4f, 0.08f, 0.1f), "RoofTile", new Vector3(0, 0, x > 0 ? 25 : -25));   // 翹起的屋簷
                P(PrimitiveType.Cube, t, new Vector3(0, 2.15f, 0.82f), new Vector3(1.4f, 0.35f, 0.05f), "Gold");
                WorldText("福德宮", s, t.TransformPoint(new Vector3(0, 2.15f, 0.85f)), facingStreet, 70, new Color(0.6f, 0.05f, 0.05f), 0.004f, new Vector2(320, 90));
                // 神桌和香爐
                P(PrimitiveType.Cube, t, new Vector3(0, 0.75f, -0.3f), new Vector3(1.4f, 0.6f, 0.6f), "Sauce");
                var burner = G("IncenseBurner", t, new Vector3(0, 0.3f, 0.4f));
                P(PrimitiveType.Cylinder, burner, new Vector3(0, 0.25f, 0), new Vector3(0.5f, 0.25f, 0.5f), "Gold");
                for (int i = 0; i < 5; i++)
                    P(PrimitiveType.Cylinder, burner, new Vector3(-0.1f + i * 0.05f, 0.65f, 0), new Vector3(0.008f, 0.15f, 0.008f), "Sauce");
                Fx("IncenseSmoke", burner, new Vector3(0, 0.8f, 0), new Vector2(0.15f, 0.1f), new Color(0.85f, 0.85f, 0.85f, 0.3f), new Color(0.7f, 0.7f, 0.7f, 0.15f), 0.12f, 3f, 0.3f, 6f, -0.02f);
                foreach (var x in new[] { -1.0f, 1.0f })
                {
                    var lantern = G("Lantern", t, new Vector3(x, 2.0f, 0.75f));
                    P(PrimitiveType.Sphere, lantern, Vector3.zero, new Vector3(0.35f, 0.45f, 0.35f), "Lantern");
                }
                PointLight(t, new Vector3(0, 1.8f, 0.5f), new Color(1f, 0.5f, 0.3f), 1.4f, 4f);
                break;
            }

            case FacilityType.PhotoWall:
            {
                // 打卡牆：霓虹愛心和夜市名字
                P(PrimitiveType.Cube, s, new Vector3(0, 1.5f, -1.3f), new Vector3(4.2f, 2.6f, 0.1f), "SignBg");
                var heart = G("NeonHeart", s, new Vector3(0, 1.7f, -1.22f));
                for (int k = 0; k < 40; k++)
                {
                    float t = k / 40f * Mathf.PI * 2f;
                    float x = 16f * Mathf.Pow(Mathf.Sin(t), 3f) / 16f;
                    float y = (13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t)) / 16f;
                    P(PrimitiveType.Sphere, heart, new Vector3(x * 0.6f, y * 0.6f, 0), Vector3.one * 0.07f, "BulbPink");
                }
                WorldText("星光夜市\n<size=40>Starlight Night Market</size>", s, s.TransformPoint(new Vector3(0, 1.75f, -1.2f)), facingStreet,
                    80, Color.white, 0.004f, new Vector2(500, 200));
                PointLight(s, new Vector3(0, 1.8f, 0.2f), new Color(1f, 0.5f, 0.8f), 1.5f, 4f);
                // 地上的腳印：站這裡拍
                foreach (var x in new[] { -0.15f, 0.15f })
                    P(PrimitiveType.Cylinder, s, new Vector3(x, 0.025f, 0.6f), new Vector3(0.12f, 0.005f, 0.25f), "Shirt4");
                break;
            }

            case FacilityType.Restroom:
            {
                // 公廁小屋：男女標誌
                P(PrimitiveType.Cube, s, new Vector3(0, 1.25f, -0.4f), new Vector3(4.4f, 2.5f, 1.9f), "Building2", null).AddComponent<BoxCollider>();
                foreach (var (x, m) in new[] { (-1.0f, "Shirt2"), (1.0f, "Shirt3") })
                {
                    P(PrimitiveType.Cube, s, new Vector3(x, 1.0f, 0.56f), new Vector3(0.9f, 2.0f, 0.04f), "DarkWood");
                    P(PrimitiveType.Cube, s, new Vector3(x, 2.15f, 0.56f), new Vector3(0.5f, 0.35f, 0.04f), m);
                }
                WorldText("廁所 WC", s, s.TransformPoint(new Vector3(0, 2.15f, 0.6f)), facingStreet, 50, Color.white, 0.004f, new Vector2(300, 70));
                break;
            }

            case FacilityType.Bench:
            {
                // 長椅、盆栽、自動販賣機
                for (int i = 0; i < 2; i++)
                {
                    var bench = G("Bench", s, new Vector3(-1.0f + i * 2.0f, 0f, 0.6f));
                    P(PrimitiveType.Cube, bench, new Vector3(0, 0.45f, 0), new Vector3(1.4f, 0.06f, 0.45f), "Wood");
                    P(PrimitiveType.Cube, bench, new Vector3(0, 0.75f, -0.2f), new Vector3(1.4f, 0.4f, 0.05f), "Wood");
                    foreach (var x in new[] { -0.6f, 0.6f })
                        P(PrimitiveType.Cube, bench, new Vector3(x, 0.22f, 0), new Vector3(0.06f, 0.45f, 0.4f), "Pole");
                }
                foreach (var x in new[] { -2.0f, 2.0f })
                {
                    var pot = G("Planter", s, new Vector3(x, 0f, -0.8f));
                    P(PrimitiveType.Cylinder, pot, new Vector3(0, 0.25f, 0), new Vector3(0.5f, 0.25f, 0.5f), "Pot");
                    P(PrimitiveType.Sphere, pot, new Vector3(0, 0.8f, 0), new Vector3(0.7f, 0.8f, 0.7f), "Leaf");
                }
                var vend = G("VendingMachine", s, new Vector3(0, 0f, -1.0f));
                P(PrimitiveType.Cube, vend, new Vector3(0, 0.9f, 0), new Vector3(0.9f, 1.8f, 0.6f), "Shirt3");
                P(PrimitiveType.Cube, vend, new Vector3(0, 1.15f, 0.31f), new Vector3(0.7f, 0.9f, 0.01f), "Screen");
                for (int k = 0; k < 8; k++)
                    P(PrimitiveType.Cylinder, vend, new Vector3(-0.27f + (k % 4) * 0.18f, 0.95f + (k / 4) * 0.4f, 0.32f), new Vector3(0.07f, 0.1f, 0.07f), Colors4[k % Colors4.Length]);
                break;
            }
        }
    }

    // ---------- 新遊戲機台 ----------

    static MiniGame BuildPitching(Transform s, Transform view)
    {
        Counter(s, 0.9f, 0.4f, 1.15f);
        // 九宮格框：藍色板子寫著 1～9，後面有擋網
        var board = G("NineGrid", s, new Vector3(0, 1.45f, -1.1f));
        P(PrimitiveType.Cube, board, new Vector3(0, 0, -0.05f), new Vector3(1.5f, 1.5f, 0.05f), "SignBg");
        var panels = new Transform[9];
        for (int i = 0; i < 9; i++)
        {
            int r = i / 3, c = i % 3;
            // 從街上看過去，板子的 +x 在左邊，所以 1 號放在 +x 那側
            var pivot = G("Panel" + (i + 1), board, new Vector3(0.42f - c * 0.42f, 0.42f - r * 0.42f - 0.2f, 0));
            var plate = P(PrimitiveType.Cube, pivot, new Vector3(0, 0.2f, 0), new Vector3(0.38f, 0.38f, 0.03f), "Shirt2");
            WorldText((i + 1).ToString(), plate.transform, pivot.TransformPoint(new Vector3(0, 0.2f, 0.02f)), s.rotation * Quaternion.Euler(0, 180, 0), 120, Color.white, 0.002f, new Vector2(150, 150));
            panels[i] = pivot;
        }
        for (int i = 0; i < 5; i++)
            P(PrimitiveType.Sphere, s, new Vector3(1.5f + (i % 3) * 0.12f, 0.95f + (i / 3) * 0.1f, 1.15f), Vector3.one * 0.09f, "White");   // 球籃
        var start = Group("ThrowStart", s, new Vector3(0.2f, 1.5f, 1.6f)).transform;
        var g = s.gameObject.AddComponent<PitchingGame>();
        g.board = board;
        g.panels = panels;
        g.throwStart = start;
        g.ballMaterial = mats["White"];
        g.markerMaterial = mats["Marker"];
        g.gameName = "棒球九宮格";
        g.description = "紅色準星會先左右移動，點一下決定位置，\n再上下移動，再點一下就丟出棒球！\n9 顆球，連成越多條線獎品越好";
        view.localPosition = new Vector3(0, 1.6f, 2.2f);
        view.localRotation = Quaternion.LookRotation(new Vector3(0, -0.12f, -3.3f));
        return g;
    }

    static MiniGame BuildPachinko(Transform s, Transform view)
    {
        Counter(s, 0.9f, 0.4f, 1.15f);
        // 直立的彈珠台：木框、釘子、下方的分數格
        var cab = G("PachinkoCabinet", s, new Vector3(0, 0f, -0.7f));
        P(PrimitiveType.Cube, cab, new Vector3(0, 0.5f, 0), new Vector3(1.4f, 1.0f, 0.5f), "Shirt3");
        var board = G("Board", cab, new Vector3(0, 1.8f, 0.1f));
        P(PrimitiveType.Cube, board, new Vector3(0, 0, -0.03f), new Vector3(1.2f, 1.6f, 0.04f), "LightWood");
        foreach (var x in new[] { -0.62f, 0.62f })
            P(PrimitiveType.Cube, board, new Vector3(x, 0, 0), new Vector3(0.05f, 1.65f, 0.1f), "Gold");
        P(PrimitiveType.Cube, board, new Vector3(0, 0.82f, 0), new Vector3(1.29f, 0.05f, 0.1f), "Gold");
        var size = new Vector2(1.1f, 1.5f);
        foreach (var peg in PachinkoGame.PegLayout(size))
            P(PrimitiveType.Cylinder, board, new Vector3(peg.x, peg.y, 0.02f), new Vector3(0.025f, 0.03f, 0.025f), "Silver", new Vector3(90, 0, 0));
        int[] scores = { 10, 30, 50, 100, 50, 30, 10 };
        float slotW = size.x / scores.Length;
        for (int i = 0; i <= scores.Length; i++)
            P(PrimitiveType.Cube, board, new Vector3(-size.x / 2f + i * slotW, -size.y / 2f + 0.08f, 0.02f), new Vector3(0.012f, 0.16f, 0.04f), "Gold");
        for (int i = 0; i < scores.Length; i++)
            WorldText(scores[i].ToString(), board, board.TransformPoint(new Vector3(-size.x / 2f + (i + 0.5f) * slotW, -size.y / 2f + 0.05f, 0.03f)), s.rotation * Quaternion.Euler(0, 180, 0),
                40, scores[i] >= 100 ? new Color(1f, 0.85f, 0.2f) : Color.white, 0.002f, new Vector2(80, 50));
        P(PrimitiveType.Cylinder, cab, new Vector3(0.5f, 0.85f, 0.26f), new Vector3(0.08f, 0.04f, 0.08f), "Silver", new Vector3(90, 0, 0));   // 發射把手
        var g = s.gameObject.AddComponent<PachinkoGame>();
        g.board = board;
        g.size = size;
        g.ballMaterial = mats["Silver"];
        g.gameName = "彈珠台";
        g.description = "按住滑鼠蓄力，放開就把彈珠彈出去！\n彈珠會撞到釘子彈來彈去，掉進下面的分數格\n5 顆彈珠，中間的 100 分最難";
        view.localPosition = new Vector3(0, 1.85f, 1.3f);
        view.localRotation = Quaternion.LookRotation(new Vector3(0, -0.05f, -2f));
        return g;
    }

    static MiniGame BuildShooting(Transform s, Transform view)
    {
        Counter(s, 0.9f, 0.5f, 1.1f);
        // 靶場背板、兩條軌道、櫃台上的玩具槍
        P(PrimitiveType.Cube, s, new Vector3(0, 1.6f, -1.3f), new Vector3(3.8f, 1.6f, 0.05f), "Shirt2");
        var rail = G("TargetRail", s, new Vector3(0, 1.55f, -1.1f));
        foreach (var y in new[] { -0.35f, 0.1f })
            P(PrimitiveType.Cube, rail, new Vector3(0, y, 0.02f), new Vector3(3.6f, 0.04f, 0.1f), "Gold");
        for (int i = 0; i < 2; i++)
        {
            var gun = G("ToyRifle", s, new Vector3(-0.6f + i * 1.2f, T + 0.04f, 1.1f), 180f + 10f - i * 20f);
            P(PrimitiveType.Cube, gun, Vector3.zero, new Vector3(0.06f, 0.06f, 0.35f), "Wood");
            P(PrimitiveType.Cylinder, gun, new Vector3(0, 0.01f, 0.3f), new Vector3(0.025f, 0.15f, 0.025f), "Black", new Vector3(90, 0, 0));
            P(PrimitiveType.Cube, gun, new Vector3(0, -0.04f, -0.08f), new Vector3(0.04f, 0.08f, 0.05f), "Wood", new Vector3(20, 0, 0));
        }
        var g = s.gameObject.AddComponent<ShootingGame>();
        g.rail = rail;
        g.duckMaterial = mats["Shirt4"];
        g.beakMaterial = mats["Mango"];
        g.gameName = "射擊打靶";
        g.description = "小鴨子會在軌道上來回移動，\n用滑鼠點擊射擊！8 發子彈\n打倒 6 隻以上可以拿大黃鴨玩偶";
        view.localPosition = new Vector3(0, 1.6f, 1.8f);
        view.localRotation = Quaternion.LookRotation(new Vector3(0, -0.02f, -2.9f));
        return g;
    }

    // ---------- 盡頭廣場與路標 ----------

    static void BuildPlaza()
    {
        var plaza = Group("Plaza").transform;
        float zs = PlazaStartZ, ze = PlazaEndZ;
        float mid = (zs + ze) / 2f;
        Prim(PrimitiveType.Cube, "Bricks", plaza, new Vector3(0, 0.01f, mid), new Vector3(BX * 2f + 6f, 0.02f, ze - zs + 2f), "Brick");
        // 中央的燈籠塔：從兩條街都看得到的地標
        var tower = G("LanternTower", plaza, new Vector3(0, 0, mid));
        P(PrimitiveType.Cylinder, tower, new Vector3(0, 0.3f, 0), new Vector3(2.2f, 0.3f, 2.2f), "Stone");
        P(PrimitiveType.Cylinder, tower, new Vector3(0, 3.5f, 0), new Vector3(0.2f, 3.5f, 0.2f), "GateRed");
        for (int ring = 0; ring < 3; ring++)
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI * 2f / 8f + ring * 0.4f;
                float r = 1.2f - ring * 0.25f;
                var lantern = G("Lantern", tower, new Vector3(Mathf.Cos(a) * r, 3.4f + ring * 1.1f, Mathf.Sin(a) * r));
                P(PrimitiveType.Sphere, lantern, Vector3.zero, new Vector3(0.4f, 0.5f, 0.4f), "Lantern");
                P(PrimitiveType.Cylinder, lantern, new Vector3(0, 0.26f, 0), new Vector3(0.18f, 0.02f, 0.18f), "Gold");
            }
        PointLight(tower, new Vector3(0, 4.5f, 0), new Color(1f, 0.45f, 0.25f), 2.5f, 14f);
        // 從燈籠塔拉到四周的燈泡串
        string[] bulbs = { "Bulb", "BulbPink", "BulbCyan", "BulbGreen" };
        foreach (var target in new[] { new Vector3(AX, 4.3f, zs), new Vector3(BX, 4.3f, zs), new Vector3(AX - 2f, 4.3f, ze), new Vector3(BX + 2f, 4.3f, ze) })
        {
            Vector3 a = new Vector3(0, 6.5f, mid);
            for (int i = 1; i <= 16; i++)
            {
                float t = i / 16f;
                Vector3 p = Vector3.Lerp(a, target, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.6f;
                P(PrimitiveType.Sphere, plaza, p, Vector3.one * 0.09f, bulbs[i % bulbs.Length]);
            }
        }
        // 廣場邊的長椅
        foreach (var x in new[] { -4.5f, 4.5f })
        {
            var bench = G("PlazaBench", plaza, new Vector3(x, 0, mid), 90f);
            P(PrimitiveType.Cube, bench, new Vector3(0, 0.45f, 0), new Vector3(1.6f, 0.06f, 0.45f), "Wood");
            foreach (var bx in new[] { -0.7f, 0.7f })
                P(PrimitiveType.Cube, bench, new Vector3(bx, 0.22f, 0), new Vector3(0.06f, 0.45f, 0.4f), "Pole");
        }
        // 中間兩排的尾端：一面大看板，提醒轉進另一條街
        var board = G("TurnSign", plaza, new Vector3(0, 0, zs + 0.8f));   // 放到柱子前面，不然中間那排的柱子擋到字
        P(PrimitiveType.Cube, board, new Vector3(0, 1.6f, 0), new Vector3(2.8f, 1.6f, 0.1f), "SignBg");
        // 看板給從廣場（+z）走回來的人看：字要轉 180°，不然是反的；面向 -z 時美食街（-x）在右手邊
        WorldText("美食街 Food Street →\n← 老街 Old Street\n<size=30>逛完一條街，轉進另一條繼續逛！</size>", plaza, board.TransformPoint(new Vector3(0, 1.6f, 0.06f)),
            Quaternion.Euler(0, 180, 0), 50, new Color(1f, 0.88f, 0.4f), 0.004f, new Vector2(660, 360));
    }

    // 入口廣場：兩條街在起點也打通，中間有導覽看板
    static void BuildEntrancePlaza()
    {
        var plaza = Group("EntrancePlaza").transform;
        float zs = MarketLayout.EntranceZ - 1f, ze = 0.3f;
        Prim(PrimitiveType.Cube, "Bricks", plaza, new Vector3(0, 0.01f, (zs + ze) / 2f), new Vector3(BX * 2f + 6f, 0.02f, ze - zs), "Brick");

        // 導覽看板：放在中間那排攤位的最前面
        var board = G("GuideBoard", plaza, new Vector3(0, 0, -1.2f));
        P(PrimitiveType.Cube, board, new Vector3(0, 1.6f, 0), new Vector3(3.2f, 2.0f, 0.12f), "SignBg");
        foreach (var x in new[] { -1.5f, 1.5f })
            P(PrimitiveType.Cube, board, new Vector3(x, 1.3f, 0), new Vector3(0.1f, 2.6f, 0.1f), "GateRed");
        WorldText("星光夜市 導覽 Guide\n<size=40>← 美食街 Food Street　　老街 Old Street →</size>\n<size=30>兩條街在盡頭的廣場相連，逛一圈再回來！\nBoth streets meet at the plaza at the far end.</size>",
            plaza, board.TransformPoint(new Vector3(0, 1.6f, -0.07f)), Quaternion.identity, 60, new Color(1f, 0.88f, 0.4f), 0.004f, new Vector2(760, 460));

        // 燈籠串：從大牌樓拉到兩條街口
        string[] bulbs = { "Bulb", "BulbPink", "BulbCyan", "BulbGreen" };
        foreach (var target in new[] { new Vector3(AX, 4.3f, 0f), new Vector3(BX, 4.3f, 0f), new Vector3(0, 4.3f, -1f) })
        {
            Vector3 a = new Vector3(0, 5.2f, MarketLayout.EntranceZ);
            for (int i = 1; i <= 14; i++)
            {
                float t = i / 14f;
                Vector3 p = Vector3.Lerp(a, target, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.6f;
                P(PrimitiveType.Sphere, plaza, p, Vector3.one * 0.09f, bulbs[i % bulbs.Length]);
            }
        }
        PointLight(plaza, new Vector3(0, 4f, -6f), new Color(1f, 0.75f, 0.5f), 1.4f, 12f);

        // 廣場兩側的長椅和盆栽
        foreach (var x in new[] { -11f, 11f })
        {
            var bench = G("Bench", plaza, new Vector3(x, 0, -6f), 90f);
            P(PrimitiveType.Cube, bench, new Vector3(0, 0.45f, 0), new Vector3(1.6f, 0.06f, 0.45f), "Wood");
            foreach (var bx in new[] { -0.7f, 0.7f })
                P(PrimitiveType.Cube, bench, new Vector3(bx, 0.22f, 0), new Vector3(0.06f, 0.45f, 0.4f), "Pole");
            var pot = G("Planter", plaza, new Vector3(x, 0, -9.5f));
            P(PrimitiveType.Cylinder, pot, new Vector3(0, 0.25f, 0), new Vector3(0.6f, 0.25f, 0.6f), "Pot");
            P(PrimitiveType.Sphere, pot, new Vector3(0, 0.85f, 0), new Vector3(0.8f, 0.9f, 0.8f), "Leaf");
        }
    }

    // 兩條街入口上方的路名牌
    static void BuildStreetSigns()
    {
        foreach (var (x, zh, en) in new[] { (AX, "美食街", "Food Street"), (BX, "老街", "Old Street") })
        {
            foreach (var z in new[] { PlazaStartZ - 2f })
            {
                var sign = G("StreetSign", null, new Vector3(x, 0, z));
                var rot = z < 10f ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
                P(PrimitiveType.Cube, sign, new Vector3(0, 4.9f, 0), new Vector3(2.4f, 0.6f, 0.08f), "GateRed");
                WorldText($"{zh}  <size=36>{en}</size>", sign, sign.TransformPoint(new Vector3(0, 4.9f, z < 10f ? -0.05f : 0.05f)), rot,
                    60, new Color(1f, 0.9f, 0.5f), 0.004f, new Vector2(560, 120));
            }
        }
    }
}
