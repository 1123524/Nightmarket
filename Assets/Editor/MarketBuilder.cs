using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// 一鍵建立夜市街道場景（選單：Night Market > Rebuild Market Scene）
public static partial class MarketBuilder
{
    const string MatDir = "Assets/Materials";
    const string SceneDir = "Assets/Scenes";
    const string FoodDir = "Assets/ThirdParty/KenneyFood";
    const string ToyDir = "Assets/ThirdParty/KenneyCharacters";      // 公仔攤的小公仔還是用方塊人
    const string CharDir = MixamoImport.CharDir;                        // 真人（Mixamo）
    const string FontPath = "Assets/ThirdParty/Fonts/NotoSansTC-Bold.ttf";
    const string ToyControllerPath = "Assets/Animations/Character.controller";
    const string ControllerPath = MixamoAnimatorBuilder.ControllerPath;
    public const string ScenePath = SceneDir + "/NightMarketWalk.unity";

    static float AX => MarketLayout.StreetAX;
    static float BX => MarketLayout.StreetBX;
    static float LastStallZ => MarketLayout.LastStallZ;
    static float PlazaStartZ => MarketLayout.PlazaStartZ;
    static float PlazaEndZ => MarketLayout.PlazaEndZ;
    static readonly string[] ToyNames = { "a", "b", "c", "e", "f", "i", "j", "k", "m", "n", "p", "q", "r" };
    static readonly string[] Characters = { "Ch02", "Ch06", "Ch08", "Ch38", "Peasant" };

    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static Font font;
    static RuntimeAnimatorController controller;
    static GameObject[] characterModels;
    static GameObject[] toyModels;
    static RuntimeAnimatorController toyController;
    static System.Random rng;

    [MenuItem("Night Market/Rebuild Market Scene")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(SceneDir)) AssetDatabase.CreateFolder("Assets", "Scenes");
        font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        MixamoAnimatorBuilder.Build();
        MixamoAnimatorBuilder.BuildGuide();
        TmpSetup.Run();
        controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        characterModels = Characters.Select(c => AssetDatabase.LoadAssetAtPath<GameObject>($"{CharDir}/Char_{c}.fbx")).ToArray();
        toyController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ToyControllerPath);
        toyModels = ToyNames.Select(c => AssetDatabase.LoadAssetAtPath<GameObject>($"{ToyDir}/character-{c}.fbx")).ToArray();
        rng = new System.Random(42);
        CreateMaterials();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Object.DestroyImmediate(GameObject.Find("Main Camera"));
        SetupLighting();

        BuildStreet();
        // 四排攤位：美食街兩排、老街兩排（中間兩排背對背）
        for (int row = 0; row < MarketData.Rows.Length; row++)
            for (int i = 0; i < MarketData.Rows[row].Length; i++)
                BuildStall(row, i);
        BuildGate(new Vector3(0, 0, MarketLayout.EntranceZ), "饒河街觀光夜市", "Raohe St. Night Market（參考設計）", 9.5f);   // 以饒河夜市為藍本
        BuildGate(new Vector3(AX, 0, MarketLayout.GateZ), "美食街", "Food Street");
        BuildGate(new Vector3(BX, 0, MarketLayout.GateZ), "老街", "Old Street");
        BuildEntrancePlaza();
        BuildGate(new Vector3(0, 0, PlazaEndZ), "星光夜市", "廣場出入口 Plaza Gate", 5f);
        BuildPlaza();
        BuildStreetSigns();
        BuildEnvironment();
        BuildStringLights();

        var player = BuildPlayer();
        BuildGuide(player);
        var gameGo = new GameObject("MarketGame");
        var game = gameGo.AddComponent<MarketGame>();
        game.font = font;
        game.player = player;
        game.unlitMaterial = UnlitMat();
        gameGo.AddComponent<MarketUI>().panelSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");   // Week 13 的圓角

        // 路人和排隊客人用資料夾裡全部的 Mixamo 人物（老闆只用 Characters 那幾個）
        if (ShowCrowd)
        {
            var crowd = new GameObject("Crowd").AddComponent<MarketCrowd>();
            crowd.characterModels = System.IO.Directory.GetFiles(CharDir, "Char_*.fbx").OrderBy(p => p)
                .Select(p => AssetDatabase.LoadAssetAtPath<GameObject>(p.Replace('\\', '/'))).ToArray();
            crowd.controller = controller;
            crowd.count = CrowdCount;
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("[Market] Scene built: " + ScenePath);
    }

    // ---------- 材質 ----------

    static void CreateMaterials()
    {
        mats.Clear();
        Mat("Asphalt", new Color(0.16f, 0.15f, 0.17f), 0.35f);
        Mat("Tile", new Color(0.45f, 0.42f, 0.4f), 0.3f);
        Mat("Wood", new Color(0.55f, 0.34f, 0.18f));
        Mat("LightWood", new Color(0.78f, 0.6f, 0.4f), 0.25f);
        Mat("DarkWood", new Color(0.3f, 0.18f, 0.1f));
        Mat("White", new Color(0.95f, 0.93f, 0.88f));
        Mat("Steel", new Color(0.8f, 0.82f, 0.86f), 0.55f, 0.15f);   // 霧面不鏽鋼（夜景沒有東西可反射，金屬感太高會變黑）
        Mat("Pole", new Color(0.15f, 0.15f, 0.15f));
        Mat("Wall", new Color(0.32f, 0.28f, 0.3f));
        Mat("SignBg", new Color(0.08f, 0.05f, 0.1f));
        Mat("GateRed", new Color(0.75f, 0.1f, 0.08f), 0.4f);
        Mat("Gold", new Color(0.9f, 0.7f, 0.2f), 0.6f, 0.5f);
        Mat("Lantern", new Color(0.9f, 0.1f, 0.05f), 0.3f, 0f, new Color(1f, 0.15f, 0.05f) * 1.5f);
        Mat("Bulb", new Color(1f, 0.85f, 0.5f), 0f, 0f, new Color(1f, 0.8f, 0.45f) * 2f);
        Mat("BulbPink", new Color(1f, 0.5f, 0.7f), 0f, 0f, new Color(1f, 0.35f, 0.6f) * 2f);
        Mat("BulbCyan", new Color(0.5f, 0.9f, 1f), 0f, 0f, new Color(0.3f, 0.85f, 1f) * 2f);
        Mat("BulbGreen", new Color(0.6f, 1f, 0.5f), 0f, 0f, new Color(0.45f, 1f, 0.35f) * 2f);
        Mat("Building", new Color(0.2f, 0.2f, 0.24f));
        Mat("Building2", new Color(0.28f, 0.24f, 0.22f));
        Mat("WindowWarm", new Color(1f, 0.8f, 0.45f), 0f, 0f, new Color(1f, 0.75f, 0.4f) * 0.9f);
        Mat("WindowDim", new Color(0.12f, 0.12f, 0.16f));
        Mat("Felt", new Color(0.12f, 0.45f, 0.2f));
        Mat("Balloon", Color.white, 0.8f);
        Mat("Ring", new Color(1f, 0.45f, 0.1f), 0.5f);
        Mat("Fish", new Color(1f, 0.45f, 0.05f), 0.6f);
        Mat("FishTail", new Color(1f, 0.75f, 0.4f), 0.4f);
        Mat("Tub", new Color(0.2f, 0.45f, 0.85f), 0.5f);
        Mat("Shirt1", new Color(0.95f, 0.95f, 0.95f));
        Mat("Shirt2", new Color(0.2f, 0.35f, 0.75f));
        Mat("Shirt3", new Color(0.9f, 0.3f, 0.3f));
        Mat("Shirt4", new Color(0.95f, 0.8f, 0.2f));
        Mat("Plush1", new Color(1f, 0.6f, 0.75f), 0.1f);
        Mat("Plush2", new Color(0.6f, 0.45f, 0.3f), 0.1f);
        Mat("Plush3", new Color(0.55f, 0.8f, 1f), 0.1f);
        Mat("Plush4", new Color(1f, 0.9f, 0.5f), 0.1f);
        Mat("Basketball", new Color(0.95f, 0.45f, 0.1f), 0.3f);
        Mat("Rim", new Color(1f, 0.3f, 0.05f), 0.5f, 0.5f);
        Mat("MachinePink", new Color(1f, 0.4f, 0.65f), 0.5f, 0f, new Color(0.5f, 0.1f, 0.25f));
        Transparent("Glass", new Color(0.8f, 0.9f, 1f, 0.18f));
        Transparent("Water", new Color(0.35f, 0.7f, 1f, 0.45f));
        Mat("BottleGlass", new Color(0.85f, 0.95f, 1f), 0.9f);
        Mat("BottleCap", new Color(0.9f, 0.15f, 0.15f), 0.5f);
        var marker = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Marker.mat");
        if (marker == null)
        {
            marker = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(marker, MatDir + "/Marker.mat");
        }
        marker.color = new Color(1f, 0.15f, 0.15f, 0.65f);
        mats["Marker"] = marker;
        CreateDecorMaterials();
    }

    static Material Mat(string name, Color color, float smoothness = 0.15f, float metallic = 0f, Color? emission = null)
    {
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.color = color;
        m.SetFloat("_Glossiness", smoothness);
        m.SetFloat("_Metallic", metallic);
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        EditorUtility.SetDirty(m);
        mats[name] = m;
        return m;
    }

    static void Transparent(string name, Color color)
    {
        var m = Mat(name, color, 0.9f);
        m.SetFloat("_Mode", 2f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = 3000;
    }

    static string StallMat(Color c)
    {
        string key = "Stall_" + ColorUtility.ToHtmlStringRGB(c);
        if (!mats.ContainsKey(key)) Mat(key, c, 0.3f);
        return key;
    }

    // ---------- 工具 ----------

    static GameObject Group(string name, Transform parent = null, Vector3? pos = null)
    {
        var go = new GameObject(name);
        if (parent) go.transform.SetParent(parent, false);
        if (pos.HasValue) go.transform.localPosition = pos.Value;
        return go;
    }

    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, string mat,
        bool collider = false, Vector3? euler = null)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        if (euler.HasValue) go.transform.localEulerAngles = euler.Value;
        go.GetComponent<Renderer>().sharedMaterial = mats[mat];
        if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static GameObject Food(string file, Transform parent, Vector3 pos, float scale, float yRot = 0f)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{FoodDir}/{file}.fbx");
        if (asset == null) { Debug.LogWarning("Missing food model " + file); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0, yRot, 0);
        go.transform.localScale = Vector3.one * scale;
        return go;
    }

    static Text WorldText(string text, Transform parent, Vector3 worldPos, Quaternion worldRot, int fontSize, Color color,
        float scale, Vector2 size, TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        go.transform.position = worldPos;
        go.transform.rotation = worldRot;
        go.GetComponent<RectTransform>().sizeDelta = size;
        go.transform.localScale = Vector3.one * scale;

        var tgo = new GameObject("Label", typeof(RectTransform));
        tgo.transform.SetParent(go.transform, false);
        var t = tgo.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = anchor;
        t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        var rt = t.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return t;
    }

    static Light PointLight(Transform parent, Vector3 pos, Color color, float intensity, float range)
    {
        var go = Group("Light", parent, pos);
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        return l;
    }

    static GameObject Character(Transform parent, Vector3 localPos, float yRot) =>
        Spawn(characterModels, controller, 1f, parent, localPos, yRot);

    static Material UnlitMat()
    {
        string path = $"{MatDir}/Unlit.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Sprites/Default")); AssetDatabase.CreateAsset(m, path); }
        m.color = Color.white;
        return m;
    }

    // 攤位老闆：會對走近的玩家叫賣（字幕泡泡＋揮手）
    static GameObject Vendor(Transform parent, StallInfo info, Vector3 localPos, float yRot)
    {
        var v = Character(parent, localPos, yRot);
        var b = v.AddComponent<Barker>();
        b.lines = BarkerLines.For(info);
        b.font = font;
        return v;
    }

    // 公仔攤架上的小公仔（方塊人，呼叫端再縮小）
    static GameObject Toy(Transform parent, Vector3 localPos, float yRot) =>
        Spawn(toyModels, toyController, 0.62f, parent, localPos, yRot);

    static GameObject Spawn(GameObject[] models, RuntimeAnimatorController ctrl, float scale, Transform parent, Vector3 localPos, float yRot)
    {
        var model = models[rng.Next(models.Length)];
        var go = (GameObject)PrefabUtility.InstantiatePrefab(model);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0, yRot, 0);
        go.transform.localScale = Vector3.one * scale;
        var anim = go.GetComponent<Animator>();
        if (anim == null) anim = go.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        anim.applyRootMotion = false;
        // 編輯器裡先擺成待機姿勢（不然場景和截圖都是 T-pose）
        if (ctrl == controller) MixamoAnimatorBuilder.Clip("Idle").SampleAnimation(go, 0f);
        return go;
    }

    static float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

    // ---------- 燈光與街道 ----------

    static void SetupLighting()
    {
        var sun = Object.FindObjectOfType<Light>();
        sun.name = "Moonlight";
        sun.color = new Color(0.45f, 0.5f, 0.85f);
        sun.intensity = 0.3f;
        sun.transform.rotation = Quaternion.Euler(55f, 30f, 0f);
        sun.shadows = LightShadows.None;

        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.34f, 0.3f, 0.42f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.05f, 0.04f, 0.1f);
        RenderSettings.fogDensity = 0.022f;
    }

    static void BuildStreet()
    {
        var street = Group("Street").transform;
        float length = PlazaEndZ + 30f;
        Prim(PrimitiveType.Plane, "Ground", street, new Vector3(0, 0, length / 2f - 15f), new Vector3(6, 1, length / 10f), "Asphalt", true);
        // 兩條街中央的白線
        foreach (var x in new[] { AX, BX })
            for (float z = -8f; z < PlazaStartZ; z += 3f)
                Prim(PrimitiveType.Cube, "Line", street, new Vector3(x, 0.005f, z), new Vector3(0.12f, 0.01f, 1.4f), "Tile");
    }

    static void BuildGate(Vector3 pos, string title, string subtitle, float half = 3.4f)
    {
        var gate = Group("Gate_" + subtitle).transform;
        gate.position = pos;
        foreach (var x in new[] { -half, half })
        {
            Prim(PrimitiveType.Cube, "Pillar", gate, new Vector3(x, 2.6f, 0), new Vector3(0.5f, 5.2f, 0.5f), "GateRed", true);
            Prim(PrimitiveType.Cube, "Base", gate, new Vector3(x, 0.2f, 0), new Vector3(0.7f, 0.4f, 0.7f), "Gold");
        }
        Prim(PrimitiveType.Cube, "Beam", gate, new Vector3(0, 5.3f, 0), new Vector3(half * 2f + 1.4f, 0.25f, 0.6f), "Gold");
        Prim(PrimitiveType.Cube, "Board", gate, new Vector3(0, 4.6f, 0), new Vector3(6.2f, 1.2f, 0.3f), "GateRed");
        foreach (var rot in new[] { 0f, 180f })
        {
            var r = Quaternion.Euler(0, rot, 0);
            Vector3 front = r * new Vector3(0, 0, -0.17f);
            WorldText(title, gate, gate.position + new Vector3(0, 4.75f, 0) + front, r, 110, new Color(1f, 0.88f, 0.4f), 0.0075f, new Vector2(800, 130));
            WorldText(subtitle, gate, gate.position + new Vector3(0, 4.2f, 0) + front, r, 40, new Color(1f, 0.95f, 0.8f), 0.0075f, new Vector2(800, 60));
        }
        foreach (var x in new[] { -2.6f, -0.9f, 0.9f, 2.6f })
        {
            var lantern = Group("Lantern", gate, new Vector3(x, 3.6f, 0)).transform;
            Prim(PrimitiveType.Sphere, "Body", lantern, Vector3.zero, new Vector3(0.45f, 0.55f, 0.45f), "Lantern");
            Prim(PrimitiveType.Cylinder, "Top", lantern, new Vector3(0, 0.28f, 0), new Vector3(0.22f, 0.03f, 0.22f), "Gold");
            Prim(PrimitiveType.Cylinder, "Bottom", lantern, new Vector3(0, -0.28f, 0), new Vector3(0.22f, 0.03f, 0.22f), "Gold");
        }
        PointLight(gate, new Vector3(0, 3.3f, -1f), new Color(1f, 0.45f, 0.25f), 1.6f, 7f);
    }

    // ---------- 攤位 ----------

    static void BuildStall(int row, int index)
    {
        var info = MarketData.Rows[row][index];
        var pos = MarketLayout.StallPosition(row, index);
        var rot = Quaternion.Euler(0, MarketLayout.RowYaw(row), 0);
        var s = Group("Stall_" + info.name).transform;
        s.SetPositionAndRotation(pos, rot);
        var stall = s.gameObject.AddComponent<Stall>();
        s.gameObject.AddComponent<UnityEngine.XR.Interaction.Toolkit.XRSimpleInteractable>();   // 射線指到時線條變白，提示可以點
        stall.row = row;
        stall.index = index;
        if (info.hot) s.gameObject.AddComponent<StallQueueSpot>().invisibleLine = !ShowCrowd;   // 熱門攤位：前面排隊
        // 看不見的感應區：玩家看向攤位任何地方都能互動
        var zone = s.gameObject.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.center = new Vector3(0, 1.5f, 0.2f);
        zone.size = new Vector3(4.8f, 3f, 3f);

        string color = StallMat(info.color);
        Color glow = Color.Lerp(info.color, Color.white, 0.45f);
        Quaternion facingStreet = rot * Quaternion.Euler(0, 180, 0);   // 文字給街上的人看

        // 結構：地板、背牆、柱子、紅白遮雨棚、招牌
        Prim(PrimitiveType.Cube, "Floor", s, new Vector3(0, 0.01f, 0), new Vector3(5f, 0.02f, 3f), "Tile");
        Prim(PrimitiveType.Cube, "BackWall", s, new Vector3(0, 1.5f, -1.45f), new Vector3(5f, 3f, 0.1f), "Wall", true);
        foreach (var x in new[] { -2.4f, 2.4f })
            Prim(PrimitiveType.Cube, "Post", s, new Vector3(x, 1.45f, 1.3f), new Vector3(0.08f, 2.9f, 0.08f), "Pole", true);
        int stripes = 9;
        for (int i = 0; i < stripes; i++)
        {
            float x = -2.7f + (i + 0.5f) * 5.4f / stripes;
            Prim(PrimitiveType.Cube, "Canopy", s, new Vector3(x, 3f, 0f), new Vector3(5.4f / stripes, 0.05f, 3.3f),
                i % 2 == 0 ? color : "White", false, new Vector3(-7f, 0, 0));
        }
        Prim(PrimitiveType.Cube, "Valance", s, new Vector3(0, 2.72f, 1.62f), new Vector3(5.4f, 0.3f, 0.04f), color);
        Prim(PrimitiveType.Cube, "SignBoard", s, new Vector3(0, 2.25f, 1.5f), new Vector3(3.2f, 0.62f, 0.08f), "SignBg");
        // 中文在上、英文在下，兩行之間留空，不重疊；中文頂端留在燈泡串（2.55 m）下面
        WorldText(info.name, s, s.TransformPoint(new Vector3(0, 2.33f, 1.55f)), facingStreet, 64, glow, 0.005f, new Vector2(620, 80));
        WorldText(info.En, s, s.TransformPoint(new Vector3(0, 2.04f, 1.55f)), facingStreet, 26, Color.white, 0.005f, new Vector2(620, 36));

        // 燈泡串與攤位燈
        string[] bulbs = { "Bulb", "BulbPink", "BulbCyan", "BulbGreen" };
        for (int b = 0; b < 14; b++)
            Prim(PrimitiveType.Sphere, "Bulb", s, new Vector3(-2.6f + b * 0.4f, 2.66f - Mathf.Sin(b / 13f * Mathf.PI) * 0.12f, 1.66f),
                Vector3.one * 0.07f, bulbs[(b + index) % bulbs.Length]);
        PointLight(s, new Vector3(0, 2.4f, 0.6f), Color.Lerp(new Color(1f, 0.85f, 0.6f), info.color, 0.25f), 2.2f, 6.5f);

        switch (info.kind)
        {
            case StallKind.Food: BuildFoodStall(s, info, facingStreet, glow); break;
            case StallKind.Goods: BuildGoodsStall(s, info); break;
            case StallKind.Game: BuildGameStall(s, info, stall, rot); break;
            case StallKind.Facility: BuildFacility(s, info, facingStreet); break;
        }
    }

    static void Counter(Transform s, float height = 1f, float depth = 0.8f, float z = 0.9f)
    {
        Prim(PrimitiveType.Cube, "Counter", s, new Vector3(0, height / 2f, z), new Vector3(4.2f, height, depth), "Wood", true);
        Prim(PrimitiveType.Cube, "CounterTop", s, new Vector3(0, height + 0.02f, z), new Vector3(4.3f, 0.04f, depth + 0.1f), "LightWood", true);
    }

    static void BuildFoodStall(Transform s, StallInfo info, Quaternion facingStreet, Color glow)
    {
        Counter(s);
        BuildFoodDecor(s, info);
        Vendor(s, info, new Vector3(-0.6f, 0f, -0.35f), 0f);   // 老闆站在設備後面

        // 背牆上的中英文菜單和料理方式
        string method = MarketData.CookingMethod(info.name);
        string menu = MenuText(method, info.items);
        Prim(PrimitiveType.Cube, "MenuBoard", s, new Vector3(0.9f, 1.62f, -1.38f), new Vector3(2.2f, 1.06f, 0.03f), "SignBg");
        WorldText(menu, s, s.TransformPoint(new Vector3(0.9f, 1.62f, -1.35f)), facingStreet, 10, Color.white, 0.004f, new Vector2(520, 250));   // 基準字小，空行才會真的小；每行大小用 <size> 指定
    }

    // 菜單：料理方式一行，每道菜「中文 價錢」＋英文小字一組，組和組之間空一小行，3 道塞得進 1.06 m 的板子
    public const string MenuGap = "<size=8> </size>";
    public static string MenuText(string method, ShopItem[] items)
    {
        string head = method != "" ? $"<size=20><color=#FFB060>{method}</color></size>\n{MenuGap}\n" : "";
        return head + string.Join($"\n{MenuGap}\n", items.Select(i =>
            $"<size=24>{i.name}  <color=#FFD24A>${i.price}</color></size>\n<size=16><color=#BBBBBB>{i.En}</color></size>"));
    }

    static void BuildGoodsStall(Transform s, StallInfo info)
    {
        Vendor(s, info, new Vector3(-0.8f, 0f, -0.4f), 0f);
        BuildGoodsDecor(s, info);
    }

    static Quaternion facingStreetOf(Quaternion rot) => rot * Quaternion.Euler(0, 180, 0);

    static void BuildGameStall(Transform s, StallInfo info, Stall stall, Quaternion rot)
    {
        Vendor(s, info, new Vector3(-2.1f, 0f, -0.9f), 30f);
        Transform view = Group("ViewPoint", s).transform;
        MiniGame mg;

        switch (info.game)
        {
            case GameType.Balloon:
            {
                Counter(s, 0.9f, 0.4f, 1.15f);
                var board = Group("BalloonBoard", s, new Vector3(0, 1.6f, -1.3f)).transform;
                Prim(PrimitiveType.Cube, "Board", board, Vector3.zero, new Vector3(3.8f, 1.7f, 0.06f), "DarkWood", true);
                var g = s.gameObject.AddComponent<BalloonGame>();
                g.board = board;
                g.balloonMaterial = mats["Balloon"];
                g.gameName = "射氣球";
                g.description = "6 支飛鏢，用滑鼠點擊牆上的氣球把它射破！\n射破 5 顆以上 → 大隻熊熊娃娃\n射破 3 顆以上 → 小熊鑰匙圈";
                view.localPosition = new Vector3(0, 1.6f, 1.7f);
                view.localRotation = Quaternion.LookRotation(new Vector3(0, -0.02f, -1f));
                // 攤位上掛的娃娃獎品
                for (int i = 0; i < 6; i++)
                    Prim(PrimitiveType.Sphere, "Prize", s, new Vector3(-2.1f + i * 0.84f, 2.6f, -1.25f), new Vector3(0.3f, 0.35f, 0.25f), new[] { "Shirt3", "Shirt4", "Shirt2" }[i % 3]);
                mg = g;
                break;
            }
            case GameType.RingToss:
            {
                Counter(s, 0.8f, 0.3f, 1.25f);
                var field = Group("Field", s, new Vector3(0, 0.12f, -0.4f)).transform;
                Prim(PrimitiveType.Cube, "Platform", s, new Vector3(0, 0.06f, -0.4f), new Vector3(4f, 0.12f, 1.8f), "Felt", true);
                var g = s.gameObject.AddComponent<RingTossGame>();
                g.field = field;
                g.bottleMaterial = mats["BottleGlass"];
                g.capMaterial = mats["BottleCap"];
                g.ringMaterial = mats["Ring"];
                g.markerMaterial = mats["Marker"];
                g.gameName = "套圈圈";
                g.description = "紅色準星會先左右移動，點一下決定位置，\n再前後移動，再點一下就把圈圈丟出去！\n5 個圈圈，套中越多獎品越好";
                view.localPosition = new Vector3(0, 2.5f, 1.5f);
                view.localRotation = Quaternion.LookRotation(new Vector3(0, -2.38f, -1.9f));
                mg = g;
                break;
            }
            case GameType.Basketball:
            {
                Counter(s, 0.9f, 0.4f, 1.15f);
                // 籃板、籃框、計分板
                Prim(PrimitiveType.Cube, "Backboard", s, new Vector3(0, 2.35f, -1.25f), new Vector3(1.4f, 0.9f, 0.05f), "White", true);
                Prim(PrimitiveType.Cube, "Square", s, new Vector3(0, 2.2f, -1.22f), new Vector3(0.5f, 0.38f, 0.01f), "Rim");
                var hoop = Group("Hoop", s, new Vector3(0, 2.0f, -0.95f)).transform;
                for (int k = 0; k < 16; k++)
                {
                    float a = k * Mathf.PI * 2f / 16f;
                    Prim(PrimitiveType.Cube, "RimSeg", hoop, new Vector3(Mathf.Cos(a) * 0.23f, 0, Mathf.Sin(a) * 0.23f), new Vector3(0.1f, 0.025f, 0.025f), "Rim", false,
                        new Vector3(0, -a * Mathf.Rad2Deg + 90f, 0));
                }
                Prim(PrimitiveType.Cylinder, "Net", hoop, new Vector3(0, -0.18f, 0), new Vector3(0.4f, 0.16f, 0.4f), "White");
                // 地上的球
                for (int k = 0; k < 5; k++)
                    Prim(PrimitiveType.Sphere, "Ball", s, new Vector3(-1.6f + k * 0.25f, 0.12f, -1.0f), Vector3.one * 0.24f, "Basketball");
                var start = Group("BallStart", s, new Vector3(0.25f, 1.25f, 1.35f)).transform;
                var g = s.gameObject.AddComponent<BasketballGame>();
                g.hoop = hoop;
                g.ballStart = start;
                g.ballMaterial = mats["Basketball"];
                g.gameName = "投籃機";
                g.description = "下方的力道條會來回跑，\n在【綠色區間】的時候點一下就會進球！\n5 顆球，投進越多獎品越好";
                view.localPosition = new Vector3(0, 1.65f, 2.1f);
                view.localRotation = Quaternion.LookRotation(new Vector3(0, 0.25f, -3f));
                mg = g;
                break;
            }
            case GameType.Claw:
            {
                // 夾娃娃機台：底座、玻璃箱、頂部招牌
                var m = Group("ClawMachine", s, new Vector3(0, 0, -0.4f)).transform;
                Prim(PrimitiveType.Cube, "Base", m, new Vector3(0, 0.45f, 0), new Vector3(1.6f, 0.9f, 1.1f), "MachinePink", true);
                Prim(PrimitiveType.Cube, "Floor", m, new Vector3(0, 0.91f, 0), new Vector3(1.5f, 0.02f, 1.0f), "Felt");
                Prim(PrimitiveType.Cube, "GlassFront", m, new Vector3(0, 1.6f, 0.54f), new Vector3(1.6f, 1.38f, 0.02f), "Glass");
                Prim(PrimitiveType.Cube, "GlassL", m, new Vector3(-0.79f, 1.6f, 0), new Vector3(0.02f, 1.38f, 1.1f), "Glass");
                Prim(PrimitiveType.Cube, "GlassR", m, new Vector3(0.79f, 1.6f, 0), new Vector3(0.02f, 1.38f, 1.1f), "Glass");
                Prim(PrimitiveType.Cube, "Back", m, new Vector3(0, 1.6f, -0.54f), new Vector3(1.6f, 1.38f, 0.02f), "DarkWood");
                foreach (var cx in new[] { -0.79f, 0.79f })
                    foreach (var cz in new[] { -0.54f, 0.54f })
                        Prim(PrimitiveType.Cube, "Frame", m, new Vector3(cx, 1.6f, cz), new Vector3(0.05f, 1.4f, 0.05f), "MachinePink");
                Prim(PrimitiveType.Cube, "Top", m, new Vector3(0, 2.45f, 0), new Vector3(1.7f, 0.32f, 1.2f), "MachinePink", true);
                WorldText("夾娃娃", s, m.TransformPoint(new Vector3(0, 2.45f, 0.61f)), facingStreetOf(rot), 80, Color.white, 0.004f, new Vector2(400, 90));
                Prim(PrimitiveType.Cube, "Chute", m, new Vector3(0.55f, 0.6f, 0.56f), new Vector3(0.35f, 0.3f, 0.04f), "SignBg");
                var inner = Group("Inner", m, new Vector3(0, 0.92f, 0)).transform;
                var g = s.gameObject.AddComponent<ClawGame>();
                g.machine = inner;
                g.area = new Vector3(1.3f, 1.3f, 0.85f);
                g.prizeMaterials = new[] { mats["Plush1"], mats["Plush2"], mats["Plush3"], mats["Plush4"] };
                g.clawMaterial = mats["Steel"];
                g.gameName = "夾娃娃機";
                g.description = "爪子會先左右移動，點一下決定位置，\n再前後移動，再點一下爪子就會夾下去！\n共 3 次機會，夾到的小熊都可以帶回家";
                view.localPosition = new Vector3(0, 1.85f, 1.35f);
                view.localRotation = Quaternion.LookRotation(new Vector3(0, -0.5f, -1.7f));
                mg = g;
                break;
            }
            case GameType.Pitching: mg = BuildPitching(s, view); break;
            case GameType.Pachinko: mg = BuildPachinko(s, view); break;
            case GameType.Shooting: mg = BuildShooting(s, view); break;
            default:
            {
                var tub = Group("Tub", s, new Vector3(0, 0, 0f)).transform;
                // 中空的水盆：盆底＋一圈盆緣，金魚在中間的水裡游
                Prim(PrimitiveType.Cylinder, "TubFloor", tub, new Vector3(0, 0.15f, 0), new Vector3(2.3f, 0.15f, 1.5f), "Tub");
                for (int k = 0; k < 28; k++)
                {
                    float a = k * Mathf.PI * 2f / 28f;
                    Prim(PrimitiveType.Cube, "TubRim", tub, new Vector3(Mathf.Cos(a) * 1.12f, 0.4f, Mathf.Sin(a) * 0.73f), new Vector3(0.3f, 0.25f, 0.08f), "Tub", false,
                        new Vector3(0, -Mathf.Atan2(Mathf.Sin(a) * 1.12f, Mathf.Cos(a) * 0.73f) * Mathf.Rad2Deg + 90f, 0));
                }
                Prim(PrimitiveType.Cylinder, "WaterSurface", tub, new Vector3(0, 0.505f, 0), new Vector3(2.1f, 0.003f, 1.32f), "Water");
                var tubCol = tub.gameObject.AddComponent<BoxCollider>();
                tubCol.center = new Vector3(0, 0.22f, 0);
                tubCol.size = new Vector3(2.2f, 0.44f, 1.4f);
                var pool = Group("Pool", tub, new Vector3(0, 0.5f, 0)).transform;
                var g = s.gameObject.AddComponent<GoldfishGame>();
                g.pool = pool;
                g.fishMaterial = mats["Fish"];
                g.fishTailMaterial = mats["FishTail"];
                g.gameName = "撈金魚";
                g.description = "用滑鼠點擊游動的金魚把牠撈起來！\n每撈一次紙網都會變弱，破掉或 25 秒到就結束\n撈到的金魚都可以帶回家";
                view.localPosition = new Vector3(0, 1.85f, 1.25f);
                view.localRotation = Quaternion.LookRotation(new Vector3(0, -1.35f, -1.25f));
                // 小板凳
                foreach (var x in new[] { -0.7f, 0.7f })
                    Prim(PrimitiveType.Cylinder, "Stool", s, new Vector3(x, 0.15f, 1.1f), new Vector3(0.3f, 0.15f, 0.3f), "Shirt2", true);
                mg = g;
                break;
            }
        }
        mg.viewPoint = view;
        stall.miniGame = mg;
    }

    // ---------- 背景 ----------

    // ---------- 周邊環境（遠景）----------
    // 和攤位、走道、人物、遊戲邏輯完全分開，之後可整塊換成 360 實景：
    // 把全景照片做成 Skybox/Panoramic 材質存成 Sky360Path，重建場景就會改用實景天空、不再產生方塊大樓。
    public const string Sky360Path = "Assets/Environment/Sky360.mat";
    static Material Sky360 => AssetDatabase.LoadAssetAtPath<Material>(Sky360Path);

    static void BuildEnvironment()
    {
        var env = Group("Environment").transform;
        var sky = Sky360;
        if (sky != null) RenderSettings.skybox = sky;
        else BuildBuildings(env);
    }

    static void BuildBuildings(Transform parent)
    {
        var root = Group("Buildings", parent).transform;
        string[] neon = { "旅社", "藥局", "KTV", "小吃", "按摩", "電玩", "書局", "茶行", "當舖", "銀樓" };
        string[] neonMats = { "BulbPink", "BulbCyan", "BulbGreen", "Bulb" };
        Color[] neonColors = { new Color(1f, 0.4f, 0.7f), new Color(0.4f, 0.9f, 1f), new Color(0.5f, 1f, 0.5f), new Color(1f, 0.85f, 0.5f) };
        int idx = 0;
        foreach (var side in new[] { -1f, 1f })
        {
            float z = -8f;
            while (z < PlazaEndZ + 4f)
            {
                float w = R(4f, 7f);
                float h = R(7f, 15f);
                var b = Group("Building", root).transform;
                b.position = new Vector3(side * (MarketLayout.StreetBX + 4.6f + 4.9f), 0, z + w / 2f);
                b.rotation = Quaternion.Euler(0, side < 0 ? 90 : -90, 0);   // 正面朝街道
                Prim(PrimitiveType.Cube, "Body", b, new Vector3(0, h / 2f, -1.5f), new Vector3(w, h, 3f), idx % 2 == 0 ? "Building" : "Building2");
                for (float wy = 4f; wy < h - 1f; wy += 1.6f)
                    for (float wx = -w / 2f + 0.8f; wx < w / 2f - 0.5f; wx += 1.2f)
                        Prim(PrimitiveType.Quad, "Window", b, new Vector3(wx, wy, 0.01f), new Vector3(0.7f, 0.9f, 1f),
                            rng.NextDouble() < 0.55 ? "WindowWarm" : "WindowDim", false, new Vector3(0, 180, 0));
                if (idx % 2 == 0)
                {
                    int c = idx % neonColors.Length;
                    var signPos = new Vector3(w / 2f - 0.6f, 6f, 0.4f);
                    Prim(PrimitiveType.Cube, "NeonBoard", b, signPos, new Vector3(0.12f, 2.6f, 0.7f), "SignBg");
                    Prim(PrimitiveType.Cube, "NeonFrame", b, signPos + new Vector3(0.04f, 0, 0), new Vector3(0.05f, 2.66f, 0.76f), neonMats[c]);
                    string vertical = string.Join("\n", neon[(idx / 2) % neon.Length].ToCharArray());
                    // 直式招牌兩面都有字
                    foreach (var dir in new[] { 1f, -1f })
                        WorldText(vertical, b, b.TransformPoint(signPos + new Vector3(0.08f * dir, 0, 0)), b.rotation * Quaternion.Euler(0, dir > 0 ? -90 : 90, 0),
                            90, neonColors[c], 0.008f, new Vector2(80, 300));
                }
                z += w + 0.2f;
                idx++;
            }
        }
    }

    static void BuildStringLights()
    {
        var root = Group("StringLights").transform;
        string[] bulbs = { "Bulb", "BulbPink", "Bulb", "BulbCyan", "Bulb", "BulbGreen" };
        foreach (var cx in new[] { AX, BX })
        for (float z = 0f; z < LastStallZ + 2f; z += 6f)
        {
            Vector3 a = new Vector3(cx - 3.2f, 4.3f, z);
            Vector3 b = new Vector3(cx + 3.2f, 4.3f, z + 3f);
            for (int i = 0; i <= 14; i++)
            {
                float t = i / 14f;
                Vector3 p = Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.5f;
                Prim(PrimitiveType.Sphere, "Bulb", root, p, Vector3.one * 0.09f, bulbs[(i + (int)z) % bulbs.Length]);
            }
            if (Mathf.RoundToInt(z) % 12 == 0)
                PointLight(root, new Vector3(cx, 3.8f, z + 1.5f), new Color(1f, 0.8f, 0.6f), 0.9f, 8f);
        }
    }

    // ---------- 玩家 ----------

    const string XRSetupPath = "Assets/Samples/XR Interaction Toolkit/2.6.4/Starter Assets/Prefabs/XR Interaction Setup.prefab";

    // XR 玩家：老師 Week 13 用的 XR Interaction Setup（XR Origin＋Interaction Manager＋XR EventSystem）
    static XRPlayer BuildPlayer()
    {
        var setup = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(XRSetupPath));
        setup.transform.SetPositionAndRotation(new Vector3(AX * 0.5f, 0f, MarketLayout.EntranceZ + 2f), Quaternion.Euler(0, 15f, 0));   // 從入口大牌樓進來
        var origin = setup.GetComponentInChildren<Unity.XR.CoreUtils.XROrigin>();
        origin.CameraYOffset = 1.6f;   // 眼睛高度
        // 拿掉移動／轉頭時四周變黑的舒適暈影（使用者要求，PC 展示不需要）
        foreach (var v in origin.GetComponentsInChildren<UnityEngine.XR.Interaction.Toolkit.TunnelingVignetteController>(true)) v.gameObject.SetActive(false);

        var cam = origin.Camera;
        cam.fieldOfView = 65f;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 200f;
        cam.clearFlags = Sky360 != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;   // 有 360 實景就顯示天空盒
        cam.backgroundColor = new Color(0.03f, 0.03f, 0.08f);

        return origin.gameObject.AddComponent<XRPlayer>();
    }

    // ---------- 入口導覽員（Week 13：UI & Dialogue System with NPC）----------

    // 逛街路人。12/13 曾拿掉（人物只有 5 種、會折返）；12/21 加到 14 種人物、改單向路線後加回來
    public const int CrowdCount = 24;
    public const bool ShowCrowd = true;   // false：不產生路人和排隊客人，熱門攤位改用看不見的隊伍

    const string GuideCharacter = "Ch06";   // 想換人改這裡（Ch02 / Ch06 / Ch08 / Ch38 / Peasant）

    static void BuildGuide(XRPlayer player)
    {
        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        var tmpFont = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(TmpSetup.FontAssetPath);
        var cam = player.GetComponent<Unity.XR.CoreUtils.XROrigin>().Camera;

        // NPC：玩家出生點右前方，面向玩家（講義 3.5）
        Vector3 spawn = new Vector3(AX * 0.5f, 0f, MarketLayout.EntranceZ + 2f);
        Vector3 npcPos = new Vector3(-1.2f, 0f, MarketLayout.EntranceZ + 4.5f);
        Vector3 toPlayer = spawn - npcPos; toPlayer.y = 0f; toPlayer.Normalize();
        var npcModel = AssetDatabase.LoadAssetAtPath<GameObject>($"{CharDir}/Char_{GuideCharacter}.fbx");
        var npc = (GameObject)PrefabUtility.InstantiatePrefab(npcModel);
        npc.name = "NPC";
        npc.transform.SetPositionAndRotation(npcPos, Quaternion.LookRotation(toPlayer));
        var anim = npc.GetComponent<Animator>() ?? npc.AddComponent<Animator>();
        anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(MixamoAnimatorBuilder.GuideControllerPath);
        anim.applyRootMotion = false;
        MixamoAnimatorBuilder.Clip("Idle").SampleAnimation(npc, 0f);

        // DialogueCanvas：XR UI Canvas（World Space），放在 NPC 旁邊、眼睛高度，正面朝玩家（講義 2.2）
        Vector3 right = Vector3.Cross(Vector3.up, -toPlayer);   // 從玩家看過去的右手邊
        var canvasGo = new GameObject("DialogueCanvas", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = cam;
        canvasGo.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 2f;
        canvasGo.AddComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>();
        var crt = (RectTransform)canvasGo.transform;
        crt.sizeDelta = new Vector2(1400, 560);
        crt.localScale = Vector3.one * 0.001f;
        crt.SetPositionAndRotation(npcPos + toPlayer * 0.4f + right * 1.15f + Vector3.up * 1.45f, Quaternion.LookRotation(-toPlayer));

        // DialoguePanel（講義 2.2–2.4）
        var panel = UiImage("DialoguePanel", crt, new Vector2(0, -60), new Vector2(1400, 420));
        UIStyle.Panel(panel, sprite);
        var tag = UiImage("SpeakerTag", panel.rectTransform, new Vector2(-480, 150), new Vector2(360, 80));
        tag.sprite = sprite; tag.type = UnityEngine.UI.Image.Type.Sliced; tag.color = UIStyle.SkyBlue;
        var speaker = UiText("SpeakerText", tag.rectTransform, Vector2.zero, new Vector2(340, 70), 36, tmpFont, Color.black, TMPro.TextAlignmentOptions.Center, true);
        var body = UiText("DialogueText", panel.rectTransform, new Vector2(0, 10), new Vector2(1280, 180), 40, tmpFont, Color.white, TMPro.TextAlignmentOptions.TopLeft, false);
        var next = UiButton("NextButton", panel.rectTransform, new Vector2(530, -140), new Vector2(260, 80), "Next", 36, tmpFont, sprite);

        // TalkButton 在 DialogueCanvas 底下、panel 上方（講義 2.4.2）
        var talk = UiButton("TalkButton", crt, new Vector2(0, 220), new Vector2(420, 60), "跟導覽員聊聊", 40, tmpFont, sprite);

        var dm = canvasGo.AddComponent<DialogueManager>();
        dm.lines = GuideLines.All;
        dm.typingSpeed = 0.03f;
        dm.dialoguePanel = panel.gameObject;
        dm.speakerText = speaker;
        dm.dialogueText = body;
        dm.nextButtonText = next.GetComponentInChildren<TMPro.TMP_Text>();
        dm.talkButton = talk.gameObject;
        dm.player = cam.transform;
        dm.npc = npc.transform;
        dm.npcAnimator = anim;
        dm.interactionDistance = 3f;   // 講義 3.11；程式預設 2 太近（頭高 1.6 m 和腳底算距離）
        UnityEditor.Events.UnityEventTools.AddPersistentListener(next.onClick, dm.Next);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(talk.onClick, dm.StartDialogue);
    }

    static UnityEngine.UI.Image UiImage(string name, RectTransform parent, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go.AddComponent<UnityEngine.UI.Image>();
    }

    static TMPro.TextMeshProUGUI UiText(string name, RectTransform parent, Vector2 pos, Vector2 size, float fontSize, TMPro.TMP_FontAsset font, Color color, TMPro.TextAlignmentOptions align, bool bold)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var t = go.AddComponent<TMPro.TextMeshProUGUI>();
        t.font = font;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.fontStyle = bold ? TMPro.FontStyles.Bold : TMPro.FontStyles.Normal;
        t.raycastTarget = false;
        return t;
    }

    static UnityEngine.UI.Button UiButton(string name, RectTransform parent, Vector2 pos, Vector2 size, string label, float fontSize, TMPro.TMP_FontAsset font, Sprite sprite)
    {
        var img = UiImage(name, parent, pos, size);
        var b = img.gameObject.AddComponent<UnityEngine.UI.Button>();
        b.targetGraphic = img;
        UIStyle.Button(b, sprite);
        var t = UiText("Text (TMP)", img.rectTransform, Vector2.zero, size, fontSize, font, UIStyle.ButtonText, TMPro.TextAlignmentOptions.Center, true);
        t.text = label;
        return b;
    }

    // ---------- 預覽與打包 ----------

    public static void BuildAndPreview()
    {
        Build();
        string dir = System.Environment.GetEnvironmentVariable("PREVIEW_DIR") ?? "Preview";
        System.IO.Directory.CreateDirectory(dir);
        var cam = Camera.main;
        Capture(cam, dir + "/market_start.png");

        var player = Object.FindObjectOfType<XRPlayer>().transform;
        player.position = new Vector3(AX + 0.5f, 0f, 14f);
        player.rotation = Quaternion.Euler(0, 15, 0);
        Capture(cam, dir + "/market_street.png");

        player.rotation = Quaternion.Euler(0, -70, 0);
        Capture(cam, dir + "/market_left.png");

        // 老街：從廣場往出口看
        player.position = new Vector3(BX - 0.5f, 0f, LastStallZ - 10f);
        player.rotation = Quaternion.Euler(0, 180, 0);
        Capture(cam, dir + "/market_oldstreet.png");

        // 盡頭廣場
        player.position = new Vector3(AX + 1f, 0f, PlazaStartZ - 1f);
        player.rotation = Quaternion.Euler(0, 60, 0);
        Capture(cam, dir + "/market_plaza.png");

        // 空拍全景（給報告用）
        cam.transform.position = new Vector3(-45f, 75f, -30f);
        cam.transform.LookAt(new Vector3(0f, 0f, PlazaStartZ * 0.5f));
        bool fog = RenderSettings.fog;
        var ambient = RenderSettings.ambientLight;
        RenderSettings.fog = false;                                  // 空拍時暫時關掉霧、調亮環境光
        RenderSettings.ambientLight = new Color(0.6f, 0.55f, 0.7f);
        Capture(cam, dir + "/market_aerial.png");
        RenderSettings.fog = fog;
        RenderSettings.ambientLight = ambient;

        // 攤位特寫：站在街上看攤位
        var closeups = System.Environment.GetEnvironmentVariable("CLOSEUPS");
        if (!string.IsNullOrEmpty(closeups))
        {
            var cc = player.GetComponent<CharacterController>();
            foreach (var name in closeups.Split(','))
            {
                var stall = Object.FindObjectsOfType<Stall>().FirstOrDefault(x => x.Info.name == name);
                if (stall == null) continue;
                // 模擬玩家站在櫃台前、稍微往下看
                Vector3 front = stall.transform.position + stall.transform.forward * 2.5f;
                cam.transform.position = new Vector3(front.x, 1.65f, front.z);
                cam.transform.LookAt(stall.transform.position + Vector3.up * 1.1f + stall.transform.forward * 0.5f);
                Capture(cam, $"{dir}/stall_{name}.png");
            }
        }

        foreach (var g in Object.FindObjectsOfType<MiniGame>())
        {
            cam.transform.SetPositionAndRotation(g.viewPoint.position, g.viewPoint.rotation);
            Capture(cam, $"{dir}/game_{g.GetType().Name}.png");
        }
    }

    public static void BuildMac()
    {
        string outPath = System.Environment.GetEnvironmentVariable("BUILD_OUT") ?? "Builds/NightMarket.app";
        PlayerSettings.runInBackground = true;
        PlayerSettings.productName = "星光夜市";
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, outPath, BuildTarget.StandaloneOSX, BuildOptions.None);   // 展示版：不要 Development 的錯誤主控台
        Debug.Log("[Market] Build result: " + report.summary.result);
    }

    static void Capture(Camera cam, string path)
    {
        var rt = new RenderTexture(1600, 900, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        cam.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
    }
}
