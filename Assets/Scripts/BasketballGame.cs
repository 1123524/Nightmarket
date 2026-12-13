using System.Collections;
using UnityEngine;

// 投籃機：力道條會來回跑，點一下投籃，力道落在綠色區間就會進球
public class BasketballGame : MiniGame
{
    public Transform hoop;             // 籃框中心
    public Transform ballStart;        // 出手位置
    public Material ballMaterial;
    public int shots = 5;
    public float sweetMin = 0.58f, sweetMax = 0.74f;

    Transform ball;
    int shotsLeft, scored;
    float power, sweep;
    bool flying;

    public override string Status
    {
        get
        {
            // 用文字畫出力道條，綠色是會進的區間
            var bar = new System.Text.StringBuilder();
            for (int i = 0; i < 20; i++)
            {
                float v = (i + 0.5f) / 20f;
                bool zone = v >= sweetMin && v <= sweetMax;
                bool filled = v <= power;
                string c = filled ? "■" : "□";
                bar.Append(zone ? $"<color=#5CFF7A>{c}</color>" : c);
            }
            return $"力道 {bar}　剩 {shotsLeft} 球　進 {scored} 球";
        }
    }

    protected override void OnBegin()
    {
        shotsLeft = shots;
        scored = 0;
        sweep = 0f;
        flying = false;
        NewBall();
    }

    void NewBall()
    {
        if (ball) Destroy(ball.gameObject);
        var b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(b.GetComponent<Collider>());
        b.name = "Basketball";
        b.transform.position = ballStart.position;
        b.transform.localScale = Vector3.one * 0.24f;
        b.GetComponent<Renderer>().sharedMaterial = ballMaterial;
        ball = b.transform;
    }

    void Update()
    {
        if (!running || flying) return;
        sweep += Time.deltaTime * 1.4f;
        power = Mathf.PingPong(sweep, 1f);
        HandlePointer();
    }

    protected override void OnClick(Ray ray)
    {
        if (!flying) StartCoroutine(Shoot(power));
    }

    IEnumerator Shoot(float p)
    {
        flying = true;
        shotsLeft--;
        AudioManager.PlayVaried("whoosh", 0.8f);

        float center = (sweetMin + sweetMax) / 2f;
        bool score = p >= sweetMin && p <= sweetMax;
        bool rim = !score && Mathf.Abs(p - center) < 0.16f;
        // 力道不夠就短，太大就長
        Vector3 toward = (hoop.position - ballStart.position);
        toward.y = 0f;
        Vector3 dir = toward.normalized;
        Vector3 target = hoop.position + dir * (score ? 0f : (p - center) * 2.2f) + Vector3.up * (score ? 0.05f : 0f);

        Vector3 start = ball.position;
        float height = 1.2f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
        {
            Vector3 pos = Vector3.Lerp(start, target, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * height;
            ball.position = pos;
            ball.Rotate(400f * Time.deltaTime, 0f, 0f);
            yield return null;
        }

        if (score)
        {
            scored++;
            AudioManager.Play("ding");
            MarketUI.Instance.Toast("進了！唰～", MarketUI.Good);
            yield return Drop(hoop.position, hoop.position + Vector3.down * 1.6f, 0.5f);
        }
        else
        {
            AudioManager.Play("thud", rim ? 0.9f : 0.5f);
            MarketUI.Instance.Toast(rim ? "打框了！" : p < center ? "太小力了！" : "太大力了！", MarketUI.Warning);
            Vector3 bounce = ball.position + dir * (p < center ? -0.6f : 0.4f) + Vector3.down * 0.3f;
            yield return Drop(ball.position, bounce, 0.35f);
            yield return Drop(bounce, new Vector3(bounce.x, 0.15f, bounce.z), 0.4f);
        }

        yield return new WaitForSeconds(0.3f);
        if (shotsLeft <= 0)
        {
            string prize = scored >= 4 ? "大獎：籃球一顆" : scored >= 2 ? "運動毛巾" : scored >= 1 ? "棒棒糖" : "安慰獎：口香糖";
            Finish(prize, $"5 球投進了 {scored} 球！");
        }
        else
        {
            NewBall();
            flying = false;
        }
    }

    IEnumerator Drop(Vector3 from, Vector3 to, float seconds)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
        {
            ball.position = Vector3.Lerp(from, to, t * t);
            yield return null;
        }
        ball.position = to;
    }
}
