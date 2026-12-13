using UnityEngine;

public enum FoodType { Chicken, Sausage, BubbleTea }
public enum CookState { Raw, Cooked, Burnt }
public enum DrinkPart { Pearls, Tea, Milk }

// 食物：雞排、香腸會隨烹煮時間變熟、變焦；珍奶要加齊珍珠、紅茶、鮮奶
public class FoodItem : MonoBehaviour
{
    public FoodType type;

    [Header("烹煮（雞排、香腸）")]
    public float cookTime = 6f;
    public float burnTime = 13f;
    public GameObject rawModel;          // 雞排：生 / 熟 換模型
    public GameObject cookedModel;
    public Color rawTint = Color.white;
    public Color cookedTint = Color.white;
    public Color burntTint = new Color(0.22f, 0.17f, 0.14f);

    [Header("珍奶")]
    public GameObject pearls;
    public Transform liquid;
    public Renderer liquidRenderer;
    public GameObject lid;

    public float Cook { get; private set; }
    public bool HasPearls { get; private set; }
    public bool HasTea { get; private set; }
    public bool HasMilk { get; private set; }
    public ItemHolder Holder { get; set; }

    Renderer[] renderers;
    Transform barRoot, barFill;
    Renderer barFillRenderer;
    float liquidLevel, liquidTarget;
    float liquidMaxHeight;

    public CookState State =>
        Cook >= burnTime ? CookState.Burnt : Cook >= cookTime ? CookState.Cooked : CookState.Raw;

    public bool IsComplete => HasPearls && HasTea && HasMilk;

    public bool IsServable => type == FoodType.BubbleTea ? IsComplete : State == CookState.Cooked;

    public static string NameOf(FoodType t)
    {
        switch (t)
        {
            case FoodType.Chicken: return "雞排";
            case FoodType.Sausage: return "烤香腸";
            default: return "珍珠奶茶";
        }
    }

    public static int PriceOf(FoodType t)
    {
        switch (t)
        {
            case FoodType.Chicken: return 80;
            case FoodType.Sausage: return 45;
            default: return 60;
        }
    }

    public string StatusText
    {
        get
        {
            if (type == FoodType.BubbleTea)
            {
                if (IsComplete) return "珍珠奶茶（完成！）";
                string missing = (HasPearls ? "" : " 珍珠") + (HasTea ? "" : " 紅茶") + (HasMilk ? "" : " 鮮奶");
                return "珍奶杯（還缺：" + missing.Trim() + "）";
            }
            switch (State)
            {
                case CookState.Raw: return NameOf(type) + (Cook > 0f ? $"（{Mathf.RoundToInt(Cook / cookTime * 100f)}%）" : "（生的）");
                case CookState.Cooked: return NameOf(type) + "（熟了！）";
                default: return NameOf(type) + "（焦掉了…）";
            }
        }
    }

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        if (liquid)
        {
            liquidMaxHeight = liquid.localScale.y;
            liquid.gameObject.SetActive(false);
        }
        if (pearls) pearls.SetActive(false);
        if (lid) lid.SetActive(false);
        UpdateCookVisual();
    }

    // ---------- 烹煮 ----------

    public void AddCook(float dt)
    {
        Cook += dt;
        UpdateCookVisual();
        if (barRoot == null) CreateBar();
        barRoot.gameObject.SetActive(true);
    }

    public void HideBar()
    {
        if (barRoot) barRoot.gameObject.SetActive(false);
    }

    void UpdateCookVisual()
    {
        if (type == FoodType.BubbleTea) return;

        if (rawModel) rawModel.SetActive(State == CookState.Raw);
        if (cookedModel) cookedModel.SetActive(State != CookState.Raw);

        Color tint;
        if (State == CookState.Raw) tint = Color.Lerp(rawTint, cookedTint, Cook / cookTime);
        else tint = Color.Lerp(cookedTint, burntTint, (Cook - cookTime) / (burnTime - cookTime));

        foreach (var r in renderers)
        {
            if (r == null) continue;
            r.material.color = tint;
        }

        if (barFill)
        {
            float f;
            Color c;
            if (State == CookState.Raw) { f = Cook / cookTime; c = new Color(1f, 0.8f, 0.2f); }
            else if (State == CookState.Cooked) { f = 1f - (Cook - cookTime) / (burnTime - cookTime); c = new Color(0.3f, 0.9f, 0.3f); }
            else { f = 1f; c = new Color(0.25f, 0.25f, 0.25f); }
            barFill.localScale = new Vector3(Mathf.Clamp01(f), 1f, 1f);
            barFill.localPosition = new Vector3(-(1f - Mathf.Clamp01(f)) * 0.5f, 0f, -0.01f);
            // 快焦掉時閃爍警告
            if (State == CookState.Cooked && f < 0.35f && Mathf.Repeat(Time.time * 4f, 1f) > 0.5f) c = new Color(1f, 0.2f, 0.2f);
            barFillRenderer.material.color = c;
        }
    }

    void CreateBar()
    {
        var mat = EffectMaterials.Unlit;
        barRoot = new GameObject("CookBar").transform;
        barRoot.SetParent(transform, false);
        barRoot.localPosition = new Vector3(0f, 0.22f, 0f);
        barRoot.localScale = new Vector3(0.22f, 0.035f, 1f);

        var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(bg.GetComponent<Collider>());
        bg.transform.SetParent(barRoot, false);
        bg.transform.localScale = new Vector3(1.06f, 1.4f, 1f);
        var bgR = bg.GetComponent<Renderer>();
        bgR.sharedMaterial = mat;
        bgR.material.color = new Color(0f, 0f, 0f, 0.7f);

        var fill = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(fill.GetComponent<Collider>());
        fill.transform.SetParent(barRoot, false);
        barFill = fill.transform;
        barFillRenderer = fill.GetComponent<Renderer>();
        barFillRenderer.sharedMaterial = mat;
        UpdateCookVisual();
    }

    // ---------- 珍奶 ----------

    public bool AddPart(DrinkPart part)
    {
        if (type != FoodType.BubbleTea) return false;
        switch (part)
        {
            case DrinkPart.Pearls:
                if (HasPearls) return false;
                HasPearls = true;
                pearls.SetActive(true);
                break;
            case DrinkPart.Tea:
                if (HasTea) return false;
                HasTea = true;
                liquidTarget += 0.55f;
                break;
            case DrinkPart.Milk:
                if (HasMilk) return false;
                HasMilk = true;
                liquidTarget += 0.35f;
                break;
        }

        if (liquidTarget > 0f) liquid.gameObject.SetActive(true);
        Color teaColor = new Color(0.42f, 0.22f, 0.1f);
        Color milkColor = new Color(0.97f, 0.95f, 0.9f);
        Color milkTea = new Color(0.82f, 0.62f, 0.42f);
        liquidRenderer.material.color = HasTea && HasMilk ? milkTea : HasTea ? teaColor : milkColor;
        if (IsComplete) lid.SetActive(true);
        return true;
    }

    void Update()
    {
        if (type == FoodType.BubbleTea && liquid && liquidLevel < liquidTarget)
        {
            liquidLevel = Mathf.MoveTowards(liquidLevel, liquidTarget, Time.deltaTime * 1.2f);
            var s = liquid.localScale;
            s.y = liquidMaxHeight * liquidLevel;
            liquid.localScale = s;
            liquid.localPosition = new Vector3(0f, s.y, 0f);
        }
        else if (barRoot && barRoot.gameObject.activeSelf)
        {
            UpdateCookVisual();
        }

        // 進度條面向鏡頭
        if (barRoot && barRoot.gameObject.activeSelf && Camera.main)
            barRoot.rotation = Quaternion.LookRotation(barRoot.position - Camera.main.transform.position);
    }

    public void SetLayerRecursive(int layer)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
    }
}
