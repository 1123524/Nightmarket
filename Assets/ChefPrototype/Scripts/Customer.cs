using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 客人：走到攤位前點餐，等待耐心歸零前收到所有餐點就付錢離開
public class Customer : MonoBehaviour, IDropTarget, IHoverInfo
{
    enum Mood { Arriving, Waiting, Leaving }

    public float walkSpeed = 1.6f;

    List<FoodType> order;
    bool[] delivered;
    float patience, maxPatience;
    Mood mood = Mood.Arriving;
    Vector3[] path;
    int pathIndex;
    int slot;
    CustomerManager manager;
    Animator animator;

    // 點餐泡泡
    Transform bubble;
    Text bubbleText;
    RectTransform patienceFill;
    Image patienceFillImage;

    public bool IsWaiting => mood == Mood.Waiting;

    public List<FoodType> PendingItems
    {
        get
        {
            var list = new List<FoodType>();
            for (int i = 0; i < order.Count; i++) if (!delivered[i]) list.Add(order[i]);
            return list;
        }
    }

    public void Init(CustomerManager mgr, int slotIndex, List<FoodType> foods, float patienceSeconds, Vector3[] walkIn)
    {
        manager = mgr;
        slot = slotIndex;
        order = foods;
        delivered = new bool[foods.Count];
        maxPatience = patience = patienceSeconds;
        path = walkIn;
        pathIndex = 0;
        transform.position = path[0];
        animator = GetComponentInChildren<Animator>();
        SetWalking(true);
        CreateBubble();
        bubble.gameObject.SetActive(false);
    }

    void Update()
    {
        if (mood == Mood.Waiting)
        {
            patience -= Time.deltaTime;
            UpdateBubble();
            if (patience <= 0f) LeaveAngry();
            return;
        }

        // 走路
        if (path == null || pathIndex >= path.Length) return;
        Vector3 target = path[pathIndex];
        Vector3 to = target - transform.position;
        to.y = 0f;
        float step = walkSpeed * Time.deltaTime;
        if (to.magnitude <= step)
        {
            transform.position = target;
            pathIndex++;
            if (pathIndex >= path.Length) ArrivedAtEnd();
        }
        else
        {
            transform.position += to.normalized * step;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), 10f * Time.deltaTime);
        }
    }

    void LateUpdate()
    {
        if (bubble && bubble.gameObject.activeSelf && Camera.main)
            bubble.rotation = Quaternion.LookRotation(bubble.position - Camera.main.transform.position);
    }

    void ArrivedAtEnd()
    {
        if (mood == Mood.Arriving)
        {
            mood = Mood.Waiting;
            SetWalking(false);
            transform.rotation = Quaternion.LookRotation(Vector3.back);
            bubble.gameObject.SetActive(true);
            UpdateBubble();
        }
        else if (mood == Mood.Leaving)
        {
            Destroy(gameObject);
        }
    }

    // ---------- 收餐 ----------

    public bool TryDrop(FoodItem item)
    {
        if (mood != Mood.Waiting) return false;

        int index = -1;
        for (int i = 0; i < order.Count; i++)
            if (!delivered[i] && order[i] == item.type) { index = i; break; }

        if (index < 0)
        {
            Say("我沒有點這個！", FloatingText.Warning);
            return false;
        }
        if (!item.IsServable)
        {
            string complaint = item.type == FoodType.BubbleTea ? "飲料還沒做好！"
                : item.State == CookState.Raw ? "還沒熟啦！" : "焦掉了啦！";
            Say(complaint, FloatingText.Warning);
            return false;
        }

        delivered[index] = true;
        Destroy(item.gameObject);
        UpdateBubble();

        bool done = true;
        foreach (var d in delivered) done &= d;
        if (done) Pay();
        return true;
    }

    void Pay()
    {
        int total = 0;
        foreach (var f in order) total += FoodItem.PriceOf(f);
        float frac = patience / maxPatience;
        int tip = frac > 0.5f ? Mathf.RoundToInt(total * 0.25f * frac / 5f) * 5 : 0;

        NMGame.Instance.CustomerServed(total + tip);
        FloatingText.Spawn(tip > 0 ? $"+${total}  小費 +${tip}" : $"+${total}", HeadPosition + Vector3.up * 0.25f, FloatingText.Money, 1.2f);
        Say(tip > 0 ? "好快！謝謝老闆！" : "謝謝！", FloatingText.Good);
        if (animator) animator.SetTrigger("Happy");
        Leave(0.9f);
    }

    void LeaveAngry()
    {
        NMGame.Instance.CustomerAngry();
        Say("等太久了啦！", FloatingText.Warning);
        if (animator) animator.SetTrigger("Angry");
        Leave(0.9f);
    }

    void Leave(float delay)
    {
        mood = Mood.Leaving;
        bubble.gameObject.SetActive(false);
        manager.FreeSlot(slot);
        StartCoroutine(LeaveAfter(delay));
    }

    System.Collections.IEnumerator LeaveAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        path = manager.ExitPath(transform.position);
        pathIndex = 0;
        SetWalking(true);
    }

    void SetWalking(bool walking)
    {
        if (animator) animator.SetBool("Walking", walking);
    }

    void Say(string text, Color color)
    {
        FloatingText.Spawn(text, HeadPosition, color);
    }

    Vector3 HeadPosition => transform.position + Vector3.up * 1.75f;

    public string HoverText
    {
        get
        {
            if (mood != Mood.Waiting) return "";
            var parts = new List<string>();
            for (int i = 0; i < order.Count; i++)
                if (!delivered[i]) parts.Add(FoodItem.NameOf(order[i]));
            return "客人想要：" + string.Join("、", parts);
        }
    }

    // ---------- 點餐泡泡 ----------

    void CreateBubble()
    {
        var font = NMGame.Instance.font;
        var go = new GameObject("OrderBubble");
        // 加上 Canvas 會把 Transform 換成 RectTransform，所以要在之後才取 transform
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        bubble = go.transform;
        bubble.SetParent(transform, false);
        bubble.localPosition = new Vector3(0f, 1.95f, 0f);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300, 80 + order.Count * 56);
        bubble.localScale = Vector3.one * 0.0022f;

        var bg = MakeImage(bubble, new Color(1f, 1f, 1f, 0.95f));
        Stretch(bg.rectTransform, 0f);

        var textGo = new GameObject("Order", typeof(RectTransform));
        textGo.transform.SetParent(bubble, false);
        bubbleText = textGo.AddComponent<Text>();
        bubbleText.font = font;
        bubbleText.fontSize = 44;
        bubbleText.alignment = TextAnchor.UpperCenter;
        bubbleText.color = new Color(0.15f, 0.1f, 0.1f);
        bubbleText.supportRichText = true;
        bubbleText.horizontalOverflow = HorizontalWrapMode.Overflow;
        Stretch(bubbleText.rectTransform, 12f);
        bubbleText.rectTransform.offsetMin = new Vector2(12f, 34f);

        var barBg = MakeImage(bubble, new Color(0.2f, 0.2f, 0.2f));
        var bbr = barBg.rectTransform;
        bbr.anchorMin = new Vector2(0f, 0f);
        bbr.anchorMax = new Vector2(1f, 0f);
        bbr.pivot = new Vector2(0.5f, 0f);
        bbr.offsetMin = new Vector2(16f, 12f);
        bbr.offsetMax = new Vector2(-16f, 32f);

        patienceFillImage = MakeImage(barBg.transform, Color.green);
        patienceFill = patienceFillImage.rectTransform;
        patienceFill.anchorMin = Vector2.zero;
        patienceFill.anchorMax = Vector2.one;
        patienceFill.offsetMin = patienceFill.offsetMax = Vector2.zero;
    }

    void UpdateBubble()
    {
        var lines = new List<string>();
        for (int i = 0; i < order.Count; i++)
            lines.Add(delivered[i]
                ? $"<color=#3A9A3A>✓ {FoodItem.NameOf(order[i])}</color>"
                : FoodItem.NameOf(order[i]));
        bubbleText.text = string.Join("\n", lines);

        float f = Mathf.Clamp01(patience / maxPatience);
        patienceFill.anchorMax = new Vector2(f, 1f);
        patienceFillImage.color = f > 0.5f ? new Color(0.3f, 0.85f, 0.3f) : f > 0.25f ? new Color(1f, 0.75f, 0.2f) : new Color(0.95f, 0.25f, 0.2f);
    }

    static Image MakeImage(Transform parent, Color color)
    {
        var go = new GameObject("Image", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    static void Stretch(RectTransform rt, float pad)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(pad, pad);
        rt.offsetMax = new Vector2(-pad, -pad);
    }
}
