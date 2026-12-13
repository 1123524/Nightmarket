using UnityEngine;
using UnityEngine.UI;

// 在世界中浮起後淡出的文字（「+$80」、「謝謝！」、「太慢了！」）
public class FloatingText : MonoBehaviour
{
    public static readonly Color Good = new Color(0.45f, 1f, 0.45f);
    public static readonly Color Money = new Color(1f, 0.85f, 0.25f);
    public static readonly Color Warning = new Color(1f, 0.45f, 0.35f);
    public static readonly Color Neutral = Color.white;

    Text text;
    float age;
    const float Life = 1.4f;

    public static void Spawn(string message, Vector3 position, Color color, float size = 1f)
    {
        var go = new GameObject("FloatingText");
        go.transform.position = position;
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 10;
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(800, 120);
        go.transform.localScale = Vector3.one * 0.0035f * size;

        var textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(go.transform, false);
        var t = textGo.AddComponent<Text>();
        t.font = NMGame.Instance ? NMGame.Instance.font : null;
        t.fontSize = 64;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;
        t.text = message;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        var trt = t.rectTransform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var outline = textGo.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(3, -3);

        go.AddComponent<FloatingText>().text = t;
    }

    void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * Time.deltaTime * 0.35f;
        if (Camera.main) transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        var c = text.color;
        c.a = Mathf.Clamp01((Life - age) / 0.4f);
        text.color = c;
        if (age >= Life) Destroy(gameObject);
    }
}
