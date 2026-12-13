using UnityEngine;

// 簡單的爆開特效：快速放大後消失
public class PopFx : MonoBehaviour
{
    public float maxSize = 0.4f;
    public float duration = 0.25f;
    float t;

    void Update()
    {
        t += Time.deltaTime;
        transform.localScale = Vector3.one * maxSize * Mathf.Clamp01(t / duration);
        if (t >= duration) Destroy(gameObject);
    }
}
