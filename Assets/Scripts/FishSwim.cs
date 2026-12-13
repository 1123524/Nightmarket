using UnityEngine;

// 金魚游泳動畫：尾巴左右擺動，身體跟著輕輕扭
public class FishSwim : MonoBehaviour
{
    public Transform tail;
    public Transform body;
    public float speed = 0.3f;      // 游動速度（越快擺越快）
    float phase;

    void Start()
    {
        phase = Random.value * 10f;
    }

    void Update()
    {
        phase += Time.deltaTime * (4f + speed * 18f);
        if (tail) tail.localRotation = Quaternion.Euler(0f, Mathf.Sin(phase) * 30f, 0f);
        if (body) body.localRotation = Quaternion.Euler(0f, Mathf.Sin(phase - 1f) * 6f, 0f);
    }
}
