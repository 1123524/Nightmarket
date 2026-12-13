using System.Collections.Generic;
using UnityEngine;

// 彈珠台：按住滑鼠蓄力，放開把彈珠彈出去，彈珠碰到釘子彈來彈去，掉進下面的分數格
public class PachinkoGame : MiniGame
{
    public Transform board;            // 台面中心（台面在 board 的 xy 平面上）
    public Material ballMaterial;
    public Vector2 size = new Vector2(1.1f, 1.5f);
    public int marbles = 5;
    public int[] slotScores = { 10, 30, 50, 100, 50, 30, 10 };

    readonly List<Vector2> pegs = new List<Vector2>();
    Transform ball;
    Vector2 pos, vel;
    bool rolling, charging;
    float power, sweep;
    int marblesLeft, score;
    const float PegRadius = 0.018f, BallRadius = 0.028f, Gravity = -2.6f;

    public override string Status
    {
        get
        {
            string bar = "";
            for (int i = 0; i < 15; i++) bar += (i + 0.5f) / 15f <= power ? "■" : "□";
            string step = rolling ? "彈珠滾動中…" : charging ? $"力道 {bar}　放開發射！" : "按住滑鼠蓄力，放開發射";
            return $"彈珠剩 {marblesLeft} 顆　分數 {score}　{step}";
        }
    }

    // 釘子的位置要和場景裡的一樣（由建造腳本用同一個方法擺）
    public static List<Vector2> PegLayout(Vector2 size)
    {
        var list = new List<Vector2>();
        for (int r = 0; r < 8; r++)
        {
            float y = size.y / 2f - 0.35f - r * 0.12f;
            int n = r % 2 == 0 ? 7 : 6;
            float off = r % 2 == 0 ? 0f : 0.07f;
            for (int c = 0; c < n; c++) list.Add(new Vector2(-0.42f + off + c * 0.14f, y));
        }
        return list;
    }

    void Awake()
    {
        pegs.AddRange(PegLayout(size));
    }

    protected override void OnBegin()
    {
        marblesLeft = marbles;
        score = 0;
        rolling = charging = false;
    }

    void Update()
    {
        if (!running) return;
        if (rolling)
        {
            Simulate(Time.deltaTime);
            return;
        }
        if (Player.TriggerDown) { charging = true; sweep = 0f; }   // 按住 Trigger 蓄力
        if (charging)
        {
            sweep += Time.deltaTime * 1.2f;
            power = Mathf.PingPong(sweep, 1f);
            if (!Player.TriggerHeld) Launch(power);                 // 放開發射
        }
    }

    // 測試用：直接用隨機力道發射
    protected override void OnClick(Ray ray)
    {
        if (!rolling) Launch(Random.value);
    }

    void Launch(float p)
    {
        charging = false;
        marblesLeft--;
        AudioManager.Play("clink", 0.8f);
        if (ball == null)
        {
            var b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(b.GetComponent<Collider>());
            b.transform.SetParent(board, false);
            b.transform.localScale = Vector3.one * BallRadius * 2f;
            b.GetComponent<Renderer>().sharedMaterial = ballMaterial;
            ball = b.transform;
        }
        ball.gameObject.SetActive(true);
        // 力道決定彈珠從上方哪裡落下
        pos = new Vector2(Mathf.Lerp(-0.45f, 0.45f, p), size.y / 2f - 0.15f);
        vel = new Vector2(Random.Range(-0.15f, 0.15f), 0f);
        rolling = true;
    }

    void Simulate(float dt)
    {
        int steps = 4;
        float h = dt / steps;
        for (int s = 0; s < steps; s++)
        {
            vel.y += Gravity * h;
            pos += vel * h;
            foreach (var peg in pegs)
            {
                Vector2 d = pos - peg;
                float min = PegRadius + BallRadius;
                if (d.sqrMagnitude < min * min)
                {
                    Vector2 n = d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.up;
                    pos = peg + n * min;
                    vel = Vector2.Reflect(vel, n) * 0.55f + new Vector2(Random.Range(-0.12f, 0.12f), 0f);
                    if (Random.value < 0.3f) AudioManager.Play("clink", 0.25f);
                }
            }
            float wall = size.x / 2f - BallRadius;
            if (Mathf.Abs(pos.x) > wall) { pos.x = Mathf.Sign(pos.x) * wall; vel.x = -vel.x * 0.5f; }
        }
        ball.localPosition = new Vector3(pos.x, pos.y, 0.04f);

        if (pos.y < -size.y / 2f + 0.12f) Land();
    }

    void Land()
    {
        rolling = false;
        int slot = Mathf.Clamp(Mathf.FloorToInt((pos.x + size.x / 2f) / (size.x / slotScores.Length)), 0, slotScores.Length - 1);
        int pts = slotScores[slot];
        score += pts;
        AudioManager.Play(pts >= 100 ? "jackpot" : "ding", 0.8f);
        MarketUI.Instance.Toast($"+{pts} 分！", pts >= 100 ? MarketUI.Gold : MarketUI.Good);
        if (marblesLeft <= 0) Invoke(nameof(End), 0.8f);
    }

    void End()
    {
        if (ball) ball.gameObject.SetActive(false);
        string prize = score >= 300 ? "大獎：彈珠汽水一箱" : score >= 150 ? "彈珠汽水" : score >= 80 ? "古早味糖果" : "安慰獎：彈珠一顆";
        Finish(prize, $"5 顆彈珠得到 {score} 分！");
    }
}
