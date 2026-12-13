using UnityEngine;
using UnityEngine.UI;

// 文字閃爍（開始畫面的「點擊開始」）
public class Blink : MonoBehaviour
{
    Graphic graphic;

    void Awake()
    {
        graphic = GetComponent<Graphic>();
    }

    void Update()
    {
        var c = graphic.color;
        c.a = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 4f);
        graphic.color = c;
    }
}
