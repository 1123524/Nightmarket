using UnityEngine;
using UnityEngine.UI;

// 畫面 UI：營業額、時間、評價、食譜、滑鼠提示、開始與結算畫面
public class NMHUD : MonoBehaviour
{
    public DragController drag;

    Font font;
    Text moneyText, timeText, repText, tooltip;
    GameObject titlePanel, endPanel;
    Text endText;
    RectTransform canvasRect;

    void Start()
    {
        font = NMGame.Instance.font;

        var canvasGo = new GameObject("HUD Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        var root = canvasGo.transform;
        canvasRect = canvasGo.GetComponent<RectTransform>();

        // 上方資訊列
        var bar = Panel(root, new Color(0.08f, 0.04f, 0.1f, 0.75f));
        Anchor(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -45), new Vector2(1100, 80));
        moneyText = Label(bar.transform, 40, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.3f));
        Anchor(moneyText.rectTransform, new Vector2(0f, 0.5f), new Vector2(200, 0), new Vector2(360, 70));
        timeText = Label(bar.transform, 40, TextAnchor.MiddleCenter, Color.white);
        Anchor(timeText.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 70));
        repText = Label(bar.transform, 40, TextAnchor.MiddleRight, new Color(1f, 0.45f, 0.5f));
        Anchor(repText.rectTransform, new Vector2(1f, 0.5f), new Vector2(-200, 0), new Vector2(360, 70));

        // 食譜卡
        var recipe = Panel(root, new Color(0.08f, 0.04f, 0.1f, 0.7f));
        Anchor(recipe.rectTransform, new Vector2(0f, 0f), new Vector2(260, 150), new Vector2(480, 250));
        var recipeText = Label(recipe.transform, 26, TextAnchor.UpperLeft, Color.white);
        Stretch(recipeText.rectTransform, 18);
        recipeText.text =
            "<b><color=#FFD24A>菜單  Menu</color></b>\n" +
            "<color=#FFB060>雞排 $80</color>  生雞排 → 油鍋 → 金黃色起鍋\n" +
            "<color=#FF8A80>烤香腸 $45</color>  生香腸 → 烤架 → 烤熟\n" +
            "<color=#C8A882>珍珠奶茶 $60</color>  杯子 → 飲料台\n      → 點 珍珠、紅茶、鮮奶\n" +
            "<size=22><color=#BBBBBB>拖曳食物交給客人｜焦掉的丟垃圾桶</color></size>";

        // 滑鼠提示
        tooltip = Label(root, 28, TextAnchor.LowerLeft, Color.white);
        tooltip.rectTransform.pivot = new Vector2(0f, 0f);
        tooltip.rectTransform.sizeDelta = new Vector2(900, 50);

        // 開始畫面
        titlePanel = Panel(root, new Color(0.05f, 0.02f, 0.08f, 0.82f)).gameObject;
        Stretch(titlePanel.GetComponent<RectTransform>(), 0);
        var title = Label(titlePanel.transform, 110, TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.3f));
        Anchor(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 230), new Vector2(1600, 160));
        title.text = "夜市小吃攤";
        var subtitle = Label(titlePanel.transform, 48, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.5f));
        Anchor(subtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 130), new Vector2(1600, 70));
        subtitle.text = "Night Market Chef";
        var howTo = Label(titlePanel.transform, 34, TextAnchor.MiddleCenter, Color.white);
        Anchor(howTo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(1600, 300));
        howTo.text =
            "營業 3 分鐘，把客人點的小吃做好交給他們！\n" +
            "點食材拿取，按住滑鼠拖曳到油鍋、烤架或飲料台\n" +
            "熟了就拖給客人，不要烤焦、也不要讓客人等太久\n" +
            "讓 5 位客人生氣就得提早收攤";
        var start = Label(titlePanel.transform, 46, TextAnchor.MiddleCenter, new Color(0.5f, 1f, 0.6f));
        Anchor(start.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -270), new Vector2(1600, 70));
        start.text = "點擊滑鼠開始營業  Click to Start";
        start.gameObject.AddComponent<Blink>();

        // 結算畫面
        endPanel = Panel(root, new Color(0.05f, 0.02f, 0.08f, 0.85f)).gameObject;
        Stretch(endPanel.GetComponent<RectTransform>(), 0);
        endText = Label(endPanel.transform, 48, TextAnchor.MiddleCenter, Color.white);
        Stretch(endText.rectTransform, 40);
        endPanel.SetActive(false);
    }

    void Update()
    {
        var g = NMGame.Instance;
        moneyText.text = $"營業額  ${g.Money}";
        int secs = Mathf.CeilToInt(g.TimeLeft);
        timeText.text = g.TimeLeft > 0f ? $"{secs / 60:00}:{secs % 60:00}" : "打烊中…";
        timeText.color = g.TimeLeft < 20f && g.TimeLeft > 0f && Mathf.Repeat(Time.time, 1f) > 0.5f ? new Color(1f, 0.4f, 0.4f) : Color.white;
        repText.text = "評價 " + new string('♥', g.Reputation) + new string('♡', g.maxReputation - g.Reputation);

        titlePanel.SetActive(g.Phase == GamePhase.Title);

        if (g.Phase == GamePhase.Ended && !endPanel.activeSelf)
        {
            endPanel.SetActive(true);
            string stars = new string('★', g.Stars) + new string('☆', 3 - g.Stars);
            string head = g.ClosedEarly ? "<color=#FF7070>客人都跑光了…提早收攤</color>" : "<color=#FFD24A>打烊囉！今天辛苦了</color>";
            endText.text =
                $"<size=80>{head}</size>\n\n" +
                $"<size=120><color=#FFD24A>{stars}</color></size>\n\n" +
                $"營業額  <color=#FFD24A>${g.Money}</color>\n" +
                $"服務客人  {g.Served} 位　　生氣離開  {g.Angry} 位\n\n" +
                "<color=#80FF99>按 R 再營業一天</color>";
        }

        // 滑鼠旁的提示文字
        string hover = drag ? drag.HoverText : "";
        tooltip.gameObject.SetActive(g.IsPlaying && !string.IsNullOrEmpty(hover));
        if (tooltip.gameObject.activeSelf)
        {
            tooltip.text = hover;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, Input.mousePosition, null, out Vector2 local);
            tooltip.rectTransform.anchorMin = tooltip.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            tooltip.rectTransform.anchoredPosition = local + new Vector2(24, 18);
        }
    }

    Image Panel(Transform parent, Color color)
    {
        var go = new GameObject("Panel", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    Text Label(Transform parent, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = color;
        t.supportRichText = true;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        var o = go.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.8f);
        o.effectDistance = new Vector2(2, -2);
        return t;
    }

    static void Anchor(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt, float pad)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(pad, pad);
        rt.offsetMax = new Vector2(-pad, -pad);
    }
}
