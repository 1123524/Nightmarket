using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// 一鍵建立夜市場景（選單：Night Market > Rebuild Scene）
public static class NightMarketBuilder
{
    const string MatDir = "Assets/Materials";
    const string PrefabDir = "Assets/ChefPrototype/Prefabs";
    const string SceneDir = "Assets/ChefPrototype/Scenes";
    const string FoodDir = "Assets/ThirdParty/KenneyFood";
    const string CharDir = "Assets/ThirdParty/KenneyCharacters";
    const string FontPath = "Assets/ThirdParty/Fonts/NotoSansTC-Bold.ttf";
    public const string ScenePath = SceneDir + "/NightMarket.unity";

    const float CounterY = 1.0f;
    static readonly Vector3 CamPos = new Vector3(0f, 2.45f, -2.6f);
    static readonly Vector3 CamLook = new Vector3(0f, 1.0f, 0.6f);
    static readonly string[] Characters = { "a", "b", "c", "e", "f", "i", "j", "k", "m", "n", "p", "q", "r" };

    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static Font font;

    [MenuItem("Night Market/Chef Prototype/Rebuild Scene")]
    public static void Build()
    {
        EnsureFolder(MatDir);
        EnsureFolder(PrefabDir);
        EnsureFolder(SceneDir);
        EnsureFolder("Assets/Animations");
        font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        CreateMaterials();
        ConfigureCharacters();
        var controller = BuildCharacterController();

        var chicken = BuildChickenPrefab();
        var sausage = BuildSausagePrefab();
        var tea = BuildTeaPrefab();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var cam = SetupCameraAndLighting();

        BuildStreet();
        BuildOurStall();
        BuildStations(chicken, sausage, tea);
        BuildOppositeStalls();
        BuildBuildings();
        BuildStringLights();

        var models = Characters.Select(c => AssetDatabase.LoadAssetAtPath<GameObject>($"{CharDir}/character-{c}.fbx")).ToArray();

        var gameGo = new GameObject("NMGame");
        var game = gameGo.AddComponent<NMGame>();
        game.font = font;
        var drag = cam.gameObject.AddComponent<DragController>();
        gameGo.AddComponent<NMHUD>().drag = drag;

        var cm = new GameObject("CustomerManager").AddComponent<CustomerManager>();
        cm.characterModels = models;
        cm.controller = controller;
        cm.slots = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            cm.slots[i] = new GameObject("Slot" + i).transform;
            cm.slots[i].SetParent(cm.transform);
            cm.slots[i].position = new Vector3(-1.45f + i * 1.45f, 0f, 1.3f);
        }

        var crowd = new GameObject("AmbientCrowd").AddComponent<AmbientCrowd>();
        crowd.characterModels = models;
        crowd.controller = controller;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[NightMarket] Scene built: " + ScenePath);
    }

    // ---------- 材質 ----------

    static void CreateMaterials()
    {
        mats.Clear();
        Mat("Asphalt", new Color(0.13f, 0.13f, 0.15f), 0.35f);
        Mat("Tile", new Color(0.55f, 0.52f, 0.48f), 0.3f);
        Mat("Wood", new Color(0.55f, 0.34f, 0.18f));
        Mat("LightWood", new Color(0.78f, 0.6f, 0.4f), 0.25f);
        Mat("DarkWood", new Color(0.3f, 0.18f, 0.1f));
        Mat("Steel", new Color(0.72f, 0.74f, 0.78f), 0.75f, metallic: 0.6f);
        Mat("DarkSteel", new Color(0.22f, 0.22f, 0.24f), 0.5f, metallic: 0.5f);
        Mat("Oil", new Color(0.78f, 0.52f, 0.12f), 0.95f);
        Mat("Coal", new Color(0.6f, 0.15f, 0.03f), 0.1f, emission: new Color(0.9f, 0.22f, 0.02f) * 0.9f);
        Mat("CanopyRed", new Color(0.82f, 0.1f, 0.1f));
        Mat("CanopyWhite", new Color(0.95f, 0.93f, 0.88f));
        Mat("CanopyYellow", new Color(0.95f, 0.75f, 0.1f));
        Mat("CanopyBlue", new Color(0.12f, 0.35f, 0.75f));
        Mat("CanopyGreen", new Color(0.1f, 0.55f, 0.3f));
        Mat("Lantern", new Color(0.9f, 0.1f, 0.05f), 0.3f, emission: new Color(1f, 0.15f, 0.05f) * 1.5f);
        Mat("Gold", new Color(0.9f, 0.7f, 0.2f), 0.6f, metallic: 0.5f);
        Mat("Bulb", new Color(1f, 0.85f, 0.5f), 0f, emission: new Color(1f, 0.8f, 0.45f) * 2f);
        Mat("BulbPink", new Color(1f, 0.5f, 0.7f), 0f, emission: new Color(1f, 0.35f, 0.6f) * 2f);
        Mat("BulbCyan", new Color(0.5f, 0.9f, 1f), 0f, emission: new Color(0.3f, 0.85f, 1f) * 2f);
        Mat("BulbGreen", new Color(0.6f, 1f, 0.5f), 0f, emission: new Color(0.45f, 1f, 0.35f) * 2f);
        Mat("Building", new Color(0.2f, 0.2f, 0.24f));
        Mat("Building2", new Color(0.28f, 0.24f, 0.22f));
        Mat("WindowWarm", new Color(1f, 0.8f, 0.45f), 0f, emission: new Color(1f, 0.75f, 0.4f) * 0.9f);
        Mat("WindowDim", new Color(0.12f, 0.12f, 0.16f));
        Mat("SignBg", new Color(0.08f, 0.05f, 0.1f));
        Mat("Pearl", new Color(0.08f, 0.05f, 0.04f), 0.85f);
        Mat("Liquid", new Color(0.82f, 0.62f, 0.42f), 0.6f);
        Mat("Straw", new Color(0.95f, 0.35f, 0.5f), 0.4f);
        Mat("MilkWhite", new Color(0.97f, 0.97f, 0.95f), 0.4f);
        Mat("TeaUrn", new Color(0.55f, 0.25f, 0.12f), 0.6f, metallic: 0.3f);
        Mat("Trash", new Color(0.2f, 0.42f, 0.3f), 0.3f);
        Mat("Pole", new Color(0.15f, 0.15f, 0.15f));
        Mat("Cloth", new Color(0.85f, 0.12f, 0.12f));
        TransparentMat("Cup", new Color(0.92f, 0.96f, 1f, 0.35f));
        TransparentMat("Lid", new Color(0.95f, 0.95f, 1f, 0.55f));

        var particle = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Particle.mat");
        if (particle == null)
        {
            particle = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(particle, MatDir + "/Particle.mat");
        }
        particle.mainTexture = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");   // 圓形柔邊粒子
        EditorUtility.SetDirty(particle);
        mats["Particle"] = particle;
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

    static void TransparentMat(string name, Color color)
    {
        var m = Mat(name, color, 0.9f);
        m.SetFloat("_Mode", 2f);   // Fade
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = 3000;
    }

    // ---------- 工具 ----------

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        AssetDatabase.CreateFolder(System.IO.Path.GetDirectoryName(path), System.IO.Path.GetFileName(path));
    }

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
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{FoodDir}/{file}.fbx"));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0, yRot, 0);
        go.transform.localScale = Vector3.one * scale;
        return go;
    }

    static BoxCollider Box(GameObject go, Vector3 center, Vector3 size)
    {
        var b = go.AddComponent<BoxCollider>();
        b.center = center;
        b.size = size;
        return b;
    }

    // 世界中的文字（招牌、標籤）
    static Text WorldText(string text, Transform parent, Vector3 pos, Quaternion rot, int fontSize, Color color,
        float scale, Vector2 size, Color? background = null)
    {
        var go = new GameObject("Text_" + text.Replace("\n", ""));
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = rot;
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        go.GetComponent<RectTransform>().sizeDelta = size;
        go.transform.localScale = Vector3.one * scale;

        if (background.HasValue)
        {
            var bg = new GameObject("Bg", typeof(RectTransform));
            bg.transform.SetParent(go.transform, false);
            var img = bg.AddComponent<Image>();
            img.color = background.Value;
            var brt = bg.GetComponent<RectTransform>();
            brt.anchorMin = Vector2.zero;
            brt.anchorMax = Vector2.one;
            brt.offsetMin = brt.offsetMax = Vector2.zero;
        }

        var tgo = new GameObject("Label", typeof(RectTransform));
        tgo.transform.SetParent(go.transform, false);
        var t = tgo.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.lineSpacing = 0.9f;
        var rt = t.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return t;
    }

    // 面向玩家鏡頭的小標籤
    static void StationLabel(string text, Vector3 pos)
    {
        var rot = Quaternion.LookRotation(pos - CamPos);
        var t = WorldText(text, null, pos, rot, 40, Color.white, 0.0017f, new Vector2(40 + text.Length * 44, 58), new Color(0.1f, 0.05f, 0.1f, 0.8f));
        t.transform.parent.name = "Label_" + text;
    }

    static PointLight Light(string name, Transform parent, Vector3 pos, Color color, float intensity, float range, bool shadows = false)
    {
        var go = Group(name, parent, pos);
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return new PointLight { light = l };
    }

    struct PointLight { public Light light; }

    // ---------- 角色動畫 ----------

    static void ConfigureCharacters()
    {
        foreach (var c in Characters)
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath($"{CharDir}/character-{c}.fbx");
            var clips = mi.defaultClipAnimations;
            foreach (var clip in clips) clip.loopTime = clip.name == "walk" || clip.name == "idle";
            mi.animationType = ModelImporterAnimationType.Generic;
            mi.clipAnimations = clips;
            mi.SaveAndReimport();
        }
    }

    static AnimationClip Clip(string name) =>
        AssetDatabase.LoadAllAssetsAtPath($"{CharDir}/character-a.fbx").OfType<AnimationClip>().First(c => c.name == name);

    static AnimatorController BuildCharacterController()
    {
        string path = "Assets/Animations/Character.controller";
        AssetDatabase.DeleteAsset(path);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        ctrl.AddParameter("Walking", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Happy", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Angry", AnimatorControllerParameterType.Trigger);
        var sm = ctrl.layers[0].stateMachine;

        var idle = sm.AddState("Idle");
        idle.motion = Clip("idle");
        var walk = sm.AddState("Walk");
        walk.motion = Clip("walk");
        var happy = sm.AddState("Happy");
        happy.motion = Clip("emote-yes");
        var angry = sm.AddState("Angry");
        angry.motion = Clip("emote-no");
        sm.defaultState = idle;

        var t = idle.AddTransition(walk);
        t.AddCondition(AnimatorConditionMode.If, 0, "Walking");
        t.hasExitTime = false; t.duration = 0.15f;
        t = walk.AddTransition(idle);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Walking");
        t.hasExitTime = false; t.duration = 0.15f;

        foreach (var (state, trigger) in new[] { (happy, "Happy"), (angry, "Angry") })
        {
            var a = sm.AddAnyStateTransition(state);
            a.AddCondition(AnimatorConditionMode.If, 0, trigger);
            a.hasExitTime = false; a.duration = 0.1f;
            a.canTransitionToSelf = false;
            var back = state.AddTransition(idle);
            back.hasExitTime = true; back.exitTime = 0.95f; back.duration = 0.15f;
        }
        return ctrl;
    }

    // ---------- 食物 Prefab ----------

    static FoodItem SavePrefab(GameObject root, string name)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabDir}/{name}.prefab");
        Object.DestroyImmediate(root);
        return prefab.GetComponent<FoodItem>();
    }

    static FoodItem BuildChickenPrefab()
    {
        var root = new GameObject("Chicken");
        Box(root, new Vector3(0, 0.04f, 0), new Vector3(0.28f, 0.1f, 0.32f));
        var raw = Food("meat-raw", root.transform, Vector3.zero, 0.55f);
        var cooked = Food("meat-cooked", root.transform, Vector3.zero, 0.55f);
        var item = root.AddComponent<FoodItem>();
        item.type = FoodType.Chicken;
        item.cookTime = 6f;
        item.burnTime = 13f;
        item.rawModel = raw;
        item.cookedModel = cooked;
        item.rawTint = new Color(1f, 0.92f, 0.9f);
        item.cookedTint = new Color(1f, 0.82f, 0.5f);
        item.burntTint = new Color(0.2f, 0.15f, 0.12f);
        return SavePrefab(root, "Chicken");
    }

    static FoodItem BuildSausagePrefab()
    {
        var root = new GameObject("Sausage");
        Box(root, new Vector3(0, 0.04f, 0), new Vector3(0.12f, 0.1f, 0.28f));
        Food("sausage", root.transform, Vector3.zero, 0.7f, 90f);
        var item = root.AddComponent<FoodItem>();
        item.type = FoodType.Sausage;
        item.cookTime = 5f;
        item.burnTime = 11f;
        item.rawTint = new Color(1f, 0.72f, 0.75f);
        item.cookedTint = new Color(0.85f, 0.42f, 0.3f);
        item.burntTint = new Color(0.2f, 0.14f, 0.12f);
        return SavePrefab(root, "Sausage");
    }

    static FoodItem BuildTeaPrefab()
    {
        var root = new GameObject("BubbleTea");
        Box(root, new Vector3(0, 0.1f, 0), new Vector3(0.13f, 0.21f, 0.13f));
        var t = root.transform;

        var pearls = Group("Pearls", t);
        var rng = new System.Random(5);
        for (int i = 0; i < 14; i++)
        {
            float a = (float)rng.NextDouble() * Mathf.PI * 2f;
            float r = (float)rng.NextDouble() * 0.035f;
            float y = 0.015f + (i / 7) * 0.02f;
            Prim(PrimitiveType.Sphere, "Pearl", pearls.transform, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), Vector3.one * 0.022f, "Pearl");
        }

        var liquidRoot = Group("LiquidRoot", t, new Vector3(0, 0.004f, 0));
        var liquid = Prim(PrimitiveType.Cylinder, "Liquid", liquidRoot.transform, new Vector3(0, 0.09f, 0), new Vector3(0.104f, 0.09f, 0.104f), "Liquid");

        Prim(PrimitiveType.Cylinder, "Cup", t, new Vector3(0, 0.1f, 0), new Vector3(0.115f, 0.1f, 0.115f), "Cup");

        var lid = Group("Lid", t);
        Prim(PrimitiveType.Cylinder, "Seal", lid.transform, new Vector3(0, 0.2f, 0), new Vector3(0.118f, 0.004f, 0.118f), "Lid");
        Prim(PrimitiveType.Cylinder, "Straw", lid.transform, new Vector3(0.015f, 0.25f, 0), new Vector3(0.014f, 0.09f, 0.014f), "Straw", false, new Vector3(0, 0, -8));

        var item = root.AddComponent<FoodItem>();
        item.type = FoodType.BubbleTea;
        item.pearls = pearls;
        item.liquid = liquid.transform;
        item.liquidRenderer = liquid.GetComponent<Renderer>();
        item.lid = lid;
        return SavePrefab(root, "BubbleTea");
    }

    // ---------- 鏡頭與燈光 ----------

    static Camera SetupCameraAndLighting()
    {
        var camGo = GameObject.Find("Main Camera");
        camGo.transform.position = CamPos;
        camGo.transform.LookAt(CamLook);
        var cam = camGo.GetComponent<Camera>();
        cam.fieldOfView = 52f;
        cam.nearClipPlane = 0.05f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.025f, 0.07f);

        var sun = Object.FindObjectOfType<Light>();
        sun.name = "Moonlight";
        sun.color = new Color(0.45f, 0.5f, 0.85f);
        sun.intensity = 0.25f;
        sun.transform.rotation = Quaternion.Euler(50f, 30f, 0f);
        sun.shadows = LightShadows.None;

        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.33f, 0.28f, 0.42f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.03f, 0.03f, 0.08f);
        RenderSettings.fogDensity = 0.02f;
        return cam;
    }

    // ---------- 場景 ----------

    static void BuildStreet()
    {
        var street = Group("Street").transform;
        Prim(PrimitiveType.Plane, "Ground", street, new Vector3(0, 0, 6), new Vector3(8, 1, 4), "Asphalt", true);
        Prim(PrimitiveType.Cube, "StallFloor", street, new Vector3(0, 0.005f, -1.3f), new Vector3(5.6f, 0.01f, 2.8f), "Tile");
    }

    static void BuildOurStall()
    {
        var stall = Group("OurStall").transform;

        // 櫃台
        var counter = Prim(PrimitiveType.Cube, "Counter", stall, new Vector3(0, 0.475f, 0), new Vector3(4.6f, 0.95f, 1.1f), "Wood", true);
        Prim(PrimitiveType.Cube, "CounterTop", stall, new Vector3(0, 0.975f, 0), new Vector3(4.7f, 0.05f, 1.2f), "LightWood", true);
        Prim(PrimitiveType.Cube, "FrontBanner", stall, new Vector3(0, 0.62f, 0.56f), new Vector3(3.2f, 0.42f, 0.02f), "Cloth");
        WorldText("阿明小吃　雞排・香腸・珍奶", stall, new Vector3(0, 0.62f, 0.58f), Quaternion.LookRotation(Vector3.back),
            60, new Color(1f, 0.9f, 0.4f), 0.004f, new Vector2(800, 100));

        // 柱子與紅白遮雨棚
        foreach (var x in new[] { -2.45f, 2.45f })
            foreach (var z in new[] { -0.75f, 0.75f })
                Prim(PrimitiveType.Cube, "Post", stall, new Vector3(x, 1.3f, z), new Vector3(0.08f, 2.6f, 0.08f), "Pole");
        int stripes = 15;
        for (int i = 0; i < stripes; i++)
        {
            float x = -2.6f + (i + 0.5f) * 5.2f / stripes;
            Prim(PrimitiveType.Cube, "Canopy", stall, new Vector3(x, 2.65f, 0f), new Vector3(5.2f / stripes, 0.04f, 1.9f),
                i % 2 == 0 ? "CanopyRed" : "CanopyWhite", false, new Vector3(-6f, 0, 0));
        }
        Prim(PrimitiveType.Cube, "Valance", stall, new Vector3(0, 2.5f, 0.95f), new Vector3(5.2f, 0.25f, 0.03f), "CanopyRed");
        WorldText("阿明小吃", stall, new Vector3(0, 2.5f, 0.97f), Quaternion.LookRotation(Vector3.back),
            70, new Color(1f, 0.95f, 0.6f), 0.0032f, new Vector2(600, 90));

        // 燈籠
        foreach (var x in new[] { -2.25f, 2.25f })
        {
            var lantern = Group("Lantern", stall, new Vector3(x, 2.42f, 0.85f)).transform;
            Prim(PrimitiveType.Cylinder, "String", lantern, new Vector3(0, 0.2f, 0), new Vector3(0.01f, 0.05f, 0.01f), "Pole");
            Prim(PrimitiveType.Sphere, "Body", lantern, Vector3.zero, new Vector3(0.32f, 0.38f, 0.32f), "Lantern");
            Prim(PrimitiveType.Cylinder, "Top", lantern, new Vector3(0, 0.19f, 0), new Vector3(0.16f, 0.02f, 0.16f), "Gold");
            Prim(PrimitiveType.Cylinder, "Bottom", lantern, new Vector3(0, -0.19f, 0), new Vector3(0.16f, 0.02f, 0.16f), "Gold");
            Light("LanternLight", lantern, new Vector3(0, -0.1f, 0.2f), new Color(1f, 0.35f, 0.2f), 1.2f, 3.5f);
        }

        // 工作燈
        var bulb = Group("WorkLight", stall, new Vector3(0, 2.56f, -0.2f)).transform;
        Prim(PrimitiveType.Sphere, "Bulb", bulb, Vector3.zero, Vector3.one * 0.12f, "Bulb");
        Prim(PrimitiveType.Cylinder, "Cord", bulb, new Vector3(0, 0.06f, 0), new Vector3(0.01f, 0.05f, 0.01f), "Pole");
        var work = Light("Light", bulb, new Vector3(0, -0.1f, 0), new Color(1f, 0.85f, 0.6f), 2.2f, 5f, true);
        work.light.renderMode = LightRenderMode.ForcePixel;
        foreach (var x in new[] { -1.6f, 1.6f })
        {
            var b = Group("SideLight", stall, new Vector3(x, 2.56f, -0.2f)).transform;
            Prim(PrimitiveType.Sphere, "Bulb", b, Vector3.zero, Vector3.one * 0.1f, "Bulb");
            Light("Light", b, new Vector3(0, -0.1f, 0), new Color(1f, 0.82f, 0.55f), 1.1f, 3.5f);
        }

        // 攤位後方的雜物
        Food("barrel", stall, new Vector3(-2.2f, 0, -1.5f), 1.2f, 30f);
        Food("bottle-oil", stall, new Vector3(-2.2f, CounterY, 0.42f), 0.5f);
        Food("shaker-pepper", stall, new Vector3(-2.05f, CounterY, 0.45f), 0.6f);
        Food("bag-flat", stall, new Vector3(1.05f, CounterY, 0.42f), 0.4f, 10f);
    }

    static void BuildStations(FoodItem chicken, FoodItem sausage, FoodItem tea)
    {
        var root = Group("Stations").transform;
        float z = -0.12f;

        // 生雞排
        var chickenSrc = Group("ChickenSource", root, new Vector3(-1.95f, CounterY, z));
        Food("cutting-board", chickenSrc.transform, Vector3.zero, 0.8f);
        for (int i = 0; i < 3; i++)
            Food("meat-raw", chickenSrc.transform, new Vector3(0, 0.05f + i * 0.035f, -0.05f + i * 0.04f), 0.5f, i * 12f);
        Box(chickenSrc, new Vector3(0, 0.08f, 0), new Vector3(0.5f, 0.18f, 0.66f));
        var cs = chickenSrc.AddComponent<IngredientSource>();
        cs.prefab = chicken;
        cs.displayName = "生雞排";
        StationLabel("生雞排", new Vector3(-1.95f, CounterY + 0.04f, -0.52f));

        // 油鍋
        var fryer = Group("Fryer", root, new Vector3(-1.15f, CounterY, z));
        var ft = fryer.transform;
        Prim(PrimitiveType.Cube, "Bottom", ft, new Vector3(0, 0.02f, 0), new Vector3(0.72f, 0.04f, 0.52f), "Steel");
        foreach (var wz in new[] { -0.245f, 0.245f })
            Prim(PrimitiveType.Cube, "Wall", ft, new Vector3(0, 0.12f, wz), new Vector3(0.72f, 0.24f, 0.03f), "Steel");
        foreach (var wx in new[] { -0.345f, 0.345f })
            Prim(PrimitiveType.Cube, "Wall", ft, new Vector3(wx, 0.12f, 0), new Vector3(0.03f, 0.24f, 0.52f), "Steel");
        Prim(PrimitiveType.Cube, "Oil", ft, new Vector3(0, 0.16f, 0), new Vector3(0.66f, 0.02f, 0.46f), "Oil");
        Prim(PrimitiveType.Cube, "Panel", ft, new Vector3(0, 0.12f, -0.265f), new Vector3(0.5f, 0.12f, 0.01f), "DarkSteel");
        Box(fryer, new Vector3(0, 0.14f, 0), new Vector3(0.72f, 0.3f, 0.52f));
        var fryerStation = fryer.AddComponent<CookStation>();
        fryerStation.displayName = "油鍋";
        fryerStation.accepts = new[] { FoodType.Chicken };
        fryerStation.slots = new[]
        {
            Group("Slot0", ft, new Vector3(-0.16f, 0.155f, 0)).transform,
            Group("Slot1", ft, new Vector3(0.16f, 0.155f, 0)).transform,
        };
        fryerStation.effects = new[]
        {
            Particles("Bubbles", ft, new Vector3(0, 0.175f, 0), new Vector3(0.6f, 0.01f, 0.4f),
                new Color(1f, 0.95f, 0.7f, 0.9f), new Color(1f, 0.8f, 0.4f, 0.6f), 0.025f, 0.3f, 0.4f, 40f, 0f),
            Particles("Steam", ft, new Vector3(0, 0.25f, 0), new Vector3(0.5f, 0.01f, 0.3f),
                new Color(1f, 1f, 1f, 0.25f), new Color(0.9f, 0.9f, 0.9f, 0.12f), 0.12f, 1.5f, 0.35f, 8f, -0.03f),
        };
        StationLabel("油鍋", new Vector3(-1.15f, CounterY + 0.04f, -0.52f));

        // 烤架
        var grill = Group("Grill", root, new Vector3(-0.2f, CounterY, z));
        var gt = grill.transform;
        Prim(PrimitiveType.Cube, "Body", gt, new Vector3(0, 0.07f, 0), new Vector3(0.82f, 0.14f, 0.48f), "DarkSteel");
        Prim(PrimitiveType.Cube, "Coals", gt, new Vector3(0, 0.15f, 0), new Vector3(0.74f, 0.02f, 0.4f), "Coal");
        for (int i = 0; i < 7; i++)
            Prim(PrimitiveType.Cylinder, "Bar", gt, new Vector3(-0.33f + i * 0.11f, 0.2f, 0), new Vector3(0.012f, 0.22f, 0.012f), "Steel", false, new Vector3(90, 0, 0));
        Light("CoalGlow", gt, new Vector3(0, 0.35f, 0), new Color(1f, 0.4f, 0.1f), 0.8f, 1.2f);
        Box(grill, new Vector3(0, 0.12f, 0), new Vector3(0.82f, 0.26f, 0.48f));
        var grillStation = grill.AddComponent<CookStation>();
        grillStation.displayName = "烤架";
        grillStation.accepts = new[] { FoodType.Sausage };
        grillStation.slots = new[]
        {
            Group("Slot0", gt, new Vector3(-0.25f, 0.21f, 0)).transform,
            Group("Slot1", gt, new Vector3(0f, 0.21f, 0)).transform,
            Group("Slot2", gt, new Vector3(0.25f, 0.21f, 0)).transform,
        };
        grillStation.effects = new[]
        {
            Particles("Smoke", gt, new Vector3(0, 0.25f, 0), new Vector3(0.7f, 0.01f, 0.35f),
                new Color(0.7f, 0.7f, 0.7f, 0.3f), new Color(0.5f, 0.5f, 0.5f, 0.15f), 0.15f, 1.8f, 0.4f, 10f, -0.04f),
        };
        // 炭火的火星一直都有
        Particles("Embers", gt, new Vector3(0, 0.2f, 0), new Vector3(0.7f, 0.01f, 0.35f),
            new Color(1f, 0.6f, 0.1f, 1f), new Color(1f, 0.3f, 0.05f, 1f), 0.012f, 0.6f, 0.5f, 6f, -0.05f);
        StationLabel("烤架", new Vector3(-0.2f, CounterY + 0.04f, -0.52f));

        // 生香腸
        var sausageSrc = Group("SausageSource", root, new Vector3(0.6f, CounterY, z));
        Food("plate", sausageSrc.transform, Vector3.zero, 0.5f);
        for (int i = 0; i < 4; i++)
            Food("sausage", sausageSrc.transform, new Vector3(-0.09f + i * 0.06f, 0.04f + (i % 2) * 0.02f, 0), 0.6f, 90f + i * 6f);
        Box(sausageSrc, new Vector3(0, 0.06f, 0), new Vector3(0.45f, 0.14f, 0.45f));
        var ss = sausageSrc.AddComponent<IngredientSource>();
        ss.prefab = sausage;
        ss.displayName = "生香腸";
        StationLabel("生香腸", new Vector3(0.6f, CounterY + 0.04f, -0.52f));

        // 飲料台與三個飲料機
        var drink = Group("DrinkStation", root, new Vector3(1.3f, CounterY, z));
        Prim(PrimitiveType.Cube, "Pad", drink.transform, new Vector3(0, 0.01f, 0), new Vector3(0.3f, 0.02f, 0.3f), "DarkSteel");
        Prim(PrimitiveType.Cube, "Grate", drink.transform, new Vector3(0, 0.022f, 0), new Vector3(0.24f, 0.005f, 0.24f), "Steel");
        Box(drink, new Vector3(0, 0.05f, 0), new Vector3(0.3f, 0.1f, 0.3f));
        var drinkStation = drink.AddComponent<DrinkStation>();
        drinkStation.displayName = "飲料台";
        drinkStation.accepts = new[] { FoodType.BubbleTea };
        drinkStation.slots = new[] { Group("Slot0", drink.transform, new Vector3(0, 0.025f, 0)).transform };
        StationLabel("飲料台", new Vector3(1.3f, CounterY + 0.04f, -0.52f));

        float dz = 0.28f;
        // 珍珠鍋
        var pearlPot = Group("Dispenser_Pearls", root, new Vector3(1.0f, CounterY, dz));
        Food("pot", pearlPot.transform, Vector3.zero, 0.45f);
        var rng = new System.Random(2);
        for (int i = 0; i < 30; i++)
            Prim(PrimitiveType.Sphere, "Pearl", pearlPot.transform,
                new Vector3(((float)rng.NextDouble() - 0.5f) * 0.2f, 0.13f + (float)rng.NextDouble() * 0.02f, ((float)rng.NextDouble() - 0.5f) * 0.2f),
                Vector3.one * 0.03f, "Pearl");
        AddDispenser(pearlPot, DrinkPart.Pearls, drinkStation, "珍珠", new Vector3(0.32f, 0.2f, 0.32f));
        StationLabel("珍珠", new Vector3(1.0f, CounterY + 0.26f, dz));

        // 紅茶桶
        var teaUrn = Group("Dispenser_Tea", root, new Vector3(1.32f, CounterY, dz));
        Prim(PrimitiveType.Cylinder, "Urn", teaUrn.transform, new Vector3(0, 0.17f, 0), new Vector3(0.18f, 0.17f, 0.18f), "TeaUrn");
        Prim(PrimitiveType.Cylinder, "Lid", teaUrn.transform, new Vector3(0, 0.35f, 0), new Vector3(0.19f, 0.015f, 0.19f), "Steel");
        Prim(PrimitiveType.Cube, "Tap", teaUrn.transform, new Vector3(0, 0.08f, -0.1f), new Vector3(0.03f, 0.03f, 0.06f), "Steel");
        AddDispenser(teaUrn, DrinkPart.Tea, drinkStation, "紅茶", new Vector3(0.2f, 0.38f, 0.2f));
        StationLabel("紅茶", new Vector3(1.32f, CounterY + 0.44f, dz));

        // 鮮奶
        var milk = Group("Dispenser_Milk", root, new Vector3(1.62f, CounterY, dz));
        Prim(PrimitiveType.Cylinder, "Jug", milk.transform, new Vector3(0, 0.14f, 0), new Vector3(0.15f, 0.14f, 0.15f), "MilkWhite");
        Prim(PrimitiveType.Cylinder, "Cap", milk.transform, new Vector3(0, 0.29f, 0), new Vector3(0.08f, 0.02f, 0.08f), "CanopyBlue");
        Prim(PrimitiveType.Cube, "Label", milk.transform, new Vector3(0, 0.14f, -0.075f), new Vector3(0.1f, 0.08f, 0.005f), "CanopyBlue");
        AddDispenser(milk, DrinkPart.Milk, drinkStation, "鮮奶", new Vector3(0.18f, 0.32f, 0.18f));
        StationLabel("鮮奶", new Vector3(1.62f, CounterY + 0.38f, dz));

        // 杯子
        var cups = Group("CupSource", root, new Vector3(1.95f, CounterY, z));
        for (int i = 0; i < 4; i++)
            Prim(PrimitiveType.Cylinder, "Cup", cups.transform, new Vector3(0, 0.1f + i * 0.03f, 0), new Vector3(0.115f, 0.1f, 0.115f), "Cup");
        Box(cups, new Vector3(0, 0.15f, 0), new Vector3(0.16f, 0.3f, 0.16f));
        var cupSrc = cups.AddComponent<IngredientSource>();
        cupSrc.prefab = tea;
        cupSrc.displayName = "杯子";
        StationLabel("杯子", new Vector3(1.95f, CounterY + 0.04f, -0.52f));

        // 暫放的盤子（靠客人那一側）
        float[] plateX = { -1.65f, -0.95f, -0.25f, 0.45f };
        foreach (var x in plateX)
        {
            var plate = Group("Plate", root, new Vector3(x, CounterY, 0.36f));
            Food("plate", plate.transform, Vector3.zero, 0.38f);
            Box(plate, new Vector3(0, 0.03f, 0), new Vector3(0.36f, 0.08f, 0.36f));
            var holder = plate.AddComponent<ItemHolder>();
            holder.displayName = "盤子（暫放）";
            holder.slots = new[] { Group("Slot", plate.transform, new Vector3(0, 0.03f, 0)).transform };
        }

        // 垃圾桶
        var trash = Group("TrashBin", root, new Vector3(2.62f, 0f, -0.45f));
        Prim(PrimitiveType.Cylinder, "Bin", trash.transform, new Vector3(0, 0.42f, 0), new Vector3(0.45f, 0.42f, 0.45f), "Trash");
        Prim(PrimitiveType.Cylinder, "Rim", trash.transform, new Vector3(0, 0.85f, 0), new Vector3(0.48f, 0.02f, 0.48f), "DarkSteel");
        Box(trash, new Vector3(0, 0.45f, 0), new Vector3(0.48f, 0.9f, 0.48f));
        trash.AddComponent<TrashBin>();
        StationLabel("垃圾桶", new Vector3(2.62f, 1.12f, -0.45f));
    }

    static void AddDispenser(GameObject go, DrinkPart part, DrinkStation station, string name, Vector3 colliderSize)
    {
        Box(go, new Vector3(0, colliderSize.y * 0.5f, 0), colliderSize);
        var d = go.AddComponent<Dispenser>();
        d.part = part;
        d.station = station;
        d.displayName = name;
    }

    static ParticleSystem Particles(string name, Transform parent, Vector3 pos, Vector3 boxSize, Color c1, Color c2,
        float size, float lifetime, float speed, float rate, float gravity)
    {
        var go = Group(name, parent, pos);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.startColor = new ParticleSystem.MinMaxGradient(c1, c2);
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 200;
        var em = ps.emission;
        em.rateOverTime = rate;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = boxSize;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 1.4f));
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mats["Particle"];
        return ps;
    }

    // ---------- 對街的攤販 ----------

    static void BuildOppositeStalls()
    {
        var root = Group("OppositeStalls").transform;
        var stalls = new[]
        {
            ("臭豆腐", "CanopyGreen", new Color(0.5f, 1f, 0.5f), "steamer"),
            ("大腸包小腸", "CanopyYellow", new Color(1f, 0.85f, 0.3f), "corn-dog"),
            ("蚵仔煎", "CanopyBlue", new Color(0.5f, 0.85f, 1f), "pan"),
            ("鹽酥雞", "CanopyRed", new Color(1f, 0.55f, 0.4f), "fries"),
            ("射氣球", "CanopyBlue", new Color(1f, 0.5f, 0.85f), "barrel"),
            ("地瓜球", "CanopyYellow", new Color(1f, 0.7f, 0.3f), "dim-sum"),
        };
        for (int i = 0; i < stalls.Length; i++)
        {
            var (name, canopy, glow, prop) = stalls[i];
            float x = -11.25f + i * 4.5f;
            var s = Group("Stall_" + name, root, new Vector3(x, 0, 7.6f)).transform;
            s.localRotation = Quaternion.Euler(0, 180f, 0);   // 面向我們

            Prim(PrimitiveType.Cube, "Counter", s, new Vector3(0, 0.5f, 0), new Vector3(3.6f, 1f, 0.9f), "DarkWood");
            Prim(PrimitiveType.Cube, "Top", s, new Vector3(0, 1.02f, 0), new Vector3(3.7f, 0.04f, 1f), "LightWood");
            Prim(PrimitiveType.Cube, "Back", s, new Vector3(0, 1.5f, -0.9f), new Vector3(3.8f, 3f, 0.1f), "Building2");
            foreach (var px in new[] { -1.85f, 1.85f })
                Prim(PrimitiveType.Cube, "Post", s, new Vector3(px, 1.3f, 0.5f), new Vector3(0.08f, 2.6f, 0.08f), "Pole");
            Prim(PrimitiveType.Cube, "Canopy", s, new Vector3(0, 2.65f, 0f), new Vector3(3.9f, 0.05f, 2f), canopy, false, new Vector3(-8, 0, 0));

            // 招牌
            Prim(PrimitiveType.Cube, "SignBoard", s, new Vector3(0, 2.25f, 0.95f), new Vector3(2.4f, 0.55f, 0.06f), "SignBg");
            WorldText(name, s, s.TransformPoint(new Vector3(0, 2.25f, 0.99f)), Quaternion.identity, 90, glow, 0.0045f, new Vector2(520, 120));

            // 攤位上的食物
            for (int k = -1; k <= 1; k++)
                Food(prop, s, new Vector3(k * 0.9f, 1.04f, 0.1f), prop == "barrel" ? 0.6f : 1.4f, 180f + k * 20f);

            Light("StallLight", s, new Vector3(0, 2.2f, 0.6f), Color.Lerp(glow, Color.white, 0.4f), 1.6f, 5f);

            // 棚子邊的燈泡串
            string[] bulbs = { "Bulb", "BulbPink", "BulbCyan", "BulbGreen" };
            for (int b = 0; b < 12; b++)
                Prim(PrimitiveType.Sphere, "Bulb", s, new Vector3(-1.8f + b * 0.33f, 2.48f - Mathf.Sin(b / 11f * Mathf.PI) * 0.12f, 1.02f),
                    Vector3.one * 0.07f, bulbs[(b + i) % bulbs.Length]);
        }
    }

    // ---------- 遠處的建築 ----------

    static void BuildBuildings()
    {
        var root = Group("Buildings").transform;
        var rng = new System.Random(11);
        string[] neon = { "旅社", "藥局", "KTV", "小吃", "按摩", "電玩", "書店", "茶行" };
        string[] neonMats = { "BulbPink", "BulbCyan", "BulbGreen", "Bulb" };
        Color[] neonColors = { new Color(1f, 0.4f, 0.7f), new Color(0.4f, 0.9f, 1f), new Color(0.5f, 1f, 0.5f), new Color(1f, 0.85f, 0.5f) };
        float x = -18f;
        int idx = 0;
        while (x < 18f)
        {
            float w = 3.5f + (float)rng.NextDouble() * 3f;
            float h = 7f + (float)rng.NextDouble() * 9f;
            float z = 10.5f + (float)rng.NextDouble() * 2f;
            var b = Group("Building", root, new Vector3(x + w / 2f, 0, z)).transform;
            Prim(PrimitiveType.Cube, "Body", b, new Vector3(0, h / 2f, 0), new Vector3(w, h, 3f), idx % 2 == 0 ? "Building" : "Building2");

            // 窗戶
            for (float wy = 3.5f; wy < h - 1f; wy += 1.6f)
                for (float wx = -w / 2f + 0.8f; wx < w / 2f - 0.5f; wx += 1.2f)
                    Prim(PrimitiveType.Quad, "Window", b, new Vector3(wx, wy, -1.51f), new Vector3(0.7f, 0.9f, 1f),
                        rng.NextDouble() < 0.55 ? "WindowWarm" : "WindowDim", false, new Vector3(0, 0, 0));

            // 直式霓虹招牌
            if (idx % 2 == 0)
            {
                int n = idx / 2 % neon.Length;
                int c = idx % neonColors.Length;
                Prim(PrimitiveType.Cube, "NeonBoard", b, new Vector3(-w / 2f + 0.5f, 5.5f, -1.8f), new Vector3(0.7f, 2.6f, 0.12f), "SignBg");
                Prim(PrimitiveType.Cube, "NeonFrame", b, new Vector3(-w / 2f + 0.5f, 5.5f, -1.75f), new Vector3(0.76f, 2.66f, 0.05f), neonMats[c]);
                string vertical = string.Join("\n", neon[n].ToCharArray());
                WorldText(vertical, b, b.TransformPoint(new Vector3(-w / 2f + 0.5f, 5.5f, -1.87f)), Quaternion.LookRotation(Vector3.forward),
                    90, neonColors[c], 0.008f, new Vector2(80, 300));
                Light("NeonGlow", b, new Vector3(-w / 2f + 0.5f, 5.5f, -2.6f), neonColors[c], 1.2f, 4f);
            }
            x += w + 0.3f;
            idx++;
        }
    }

    static void BuildStringLights()
    {
        var root = Group("StringLights").transform;
        string[] bulbs = { "Bulb", "BulbPink", "Bulb", "BulbCyan", "Bulb", "BulbGreen" };
        foreach (var z in new[] { 3.4f, 5.6f })
        {
            for (float seg = -12f; seg < 12f; seg += 4f)
            {
                for (int i = 0; i <= 10; i++)
                {
                    float t = i / 10f;
                    float y = 3.4f - Mathf.Sin(t * Mathf.PI) * 0.35f;
                    Prim(PrimitiveType.Sphere, "Bulb", root, new Vector3(seg + t * 4f, y, z), Vector3.one * 0.08f,
                        bulbs[Mathf.Abs(i + (int)seg) % bulbs.Length]);
                }
                Prim(PrimitiveType.Cube, "Pole", root, new Vector3(seg, 1.75f, z), new Vector3(0.06f, 3.5f, 0.06f), "Pole");
                if (Mathf.Abs(seg % 8f) < 0.01f)
                    Light("StreetGlow", root, new Vector3(seg + 2f, 3f, z), new Color(1f, 0.8f, 0.55f), 0.9f, 7f);
            }
        }
    }

    // ---------- 預覽與打包（給 batchmode 用） ----------

    public static void BuildAndPreview()
    {
        Build();
        string dir = System.Environment.GetEnvironmentVariable("PREVIEW_DIR") ?? "Preview";
        System.IO.Directory.CreateDirectory(dir);

        // 擺幾個客人和食物讓預覽圖比較熱鬧
        var temp = new List<GameObject>();
        string[] chars = { "b", "f", "k" };
        for (int i = 0; i < 3; i++)
        {
            var c = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{CharDir}/character-{chars[i]}.fbx"));
            c.transform.position = new Vector3(-1.45f + i * 1.45f, 0, 1.3f);
            c.transform.rotation = Quaternion.LookRotation(Vector3.back);
            c.transform.localScale = Vector3.one * 0.6f;
            temp.Add(c);
        }
        var chicken = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "/Chicken.prefab"));
        chicken.transform.position = new Vector3(-1.31f, CounterY + 0.19f, -0.12f);
        var sausage = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "/Sausage.prefab"));
        sausage.transform.position = new Vector3(-0.2f, CounterY + 0.21f, -0.12f);
        var tea = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "/BubbleTea.prefab"));
        tea.transform.position = new Vector3(1.3f, CounterY + 0.025f, -0.12f);
        temp.Add(chicken); temp.Add(sausage); temp.Add(tea);

        var cam = Camera.main;
        Capture(cam, dir + "/player_view.png");

        var overview = new GameObject("OverviewCam").AddComponent<Camera>();
        overview.CopyFrom(cam);
        overview.transform.position = new Vector3(5.5f, 4.2f, 4.5f);
        overview.transform.LookAt(new Vector3(0, 1f, 1f));
        Capture(overview, dir + "/overview.png");

        overview.transform.position = new Vector3(0f, 2.2f, 5.2f);
        overview.transform.LookAt(new Vector3(0, 1.3f, 0f));
        Capture(overview, dir + "/front.png");
        Object.DestroyImmediate(overview.gameObject);
        foreach (var t in temp) Object.DestroyImmediate(t);
    }

    public static void BuildMac()
    {
        string outPath = System.Environment.GetEnvironmentVariable("BUILD_OUT") ?? "Builds/NightMarket.app";
        PlayerSettings.runInBackground = true;
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, outPath, BuildTarget.StandaloneOSX, BuildOptions.Development);
        Debug.Log("[NightMarket] Build result: " + report.summary.result);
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
