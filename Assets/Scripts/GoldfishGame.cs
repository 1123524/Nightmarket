using System.Collections.Generic;
using UnityEngine;

// 撈金魚：點擊游動的金魚把牠撈起來，每撈一次紙網就會變弱，破掉或時間到就結束
public class GoldfishGame : MiniGame
{
    public Transform pool;             // 水面中心
    public Vector2 poolSize = new Vector2(1.9f, 1.1f);
    public Material fishMaterial;
    public Material fishTailMaterial;
    public int fishCount = 12;
    public float timeLimit = 25f;

    class Fish
    {
        public Transform t;
        public Vector3 target;
        public float speed;
    }

    readonly List<Fish> fish = new List<Fish>();
    float paper, timeLeft;
    int caught;
    bool ending;

    public override string Status =>
        $"撈到 {caught} 條　紙網 {new string('■', Mathf.CeilToInt(paper / 20f))}{new string('□', 5 - Mathf.CeilToInt(paper / 20f))}　剩 {Mathf.CeilToInt(timeLeft)} 秒";

    // 還沒開始玩，水盆裡就有金魚在游
    void Start()
    {
        RespawnFish();
    }

    protected override void OnBegin()
    {
        paper = 100f;
        timeLeft = timeLimit;
        caught = 0;
        ending = false;
        RespawnFish();
        AudioManager.StartLoop("water", 0.8f);
    }

    void RespawnFish()
    {
        foreach (var f in fish) if (f.t) Destroy(f.t.gameObject);
        fish.Clear();
        for (int i = 0; i < fishCount; i++) SpawnFish();
    }

    void SpawnFish()
    {
        var t = GoldfishModel.Create(pool, fishMaterial, fishTailMaterial);
        t.localScale = Vector3.one * 1.8f;   // 從上面看才看得清楚
        var f = new Fish { t = t, speed = Random.Range(0.12f, 0.35f) };
        t.localPosition = RandomPoint();
        t.localRotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        t.GetComponent<FishSwim>().speed = f.speed;
        f.target = RandomPoint();
        fish.Add(f);
    }

    Vector3 RandomPoint() =>
        new Vector3(Random.Range(-poolSize.x, poolSize.x) * 0.42f, -0.07f, Random.Range(-poolSize.y, poolSize.y) * 0.4f);

    void Update()
    {
        // 金魚隨時都在游：慢慢轉向目標點，像真的魚一樣繞來繞去
        foreach (var f in fish)
        {
            Vector3 to = f.target - f.t.localPosition;
            to.y = 0f;
            if (to.magnitude < 0.06f) { f.target = RandomPoint(); continue; }
            var want = Quaternion.LookRotation(to);
            f.t.localRotation = Quaternion.RotateTowards(f.t.localRotation, want, 90f * Time.deltaTime);
            f.t.localPosition += f.t.localRotation * Vector3.forward * f.speed * Time.deltaTime;
            var p = f.t.localPosition;
            p.x = Mathf.Clamp(p.x, -poolSize.x * 0.45f, poolSize.x * 0.45f);
            p.z = Mathf.Clamp(p.z, -poolSize.y * 0.43f, poolSize.y * 0.43f);
            f.t.localPosition = p;
        }

        if (!running) return;
        if (ending) return;
        timeLeft -= Time.deltaTime;

        HandlePointer();

        if (paper <= 0f || timeLeft <= 0f || fish.Count == 0)
        {
            ending = true;
            if (paper <= 0f)
            {
                AudioManager.Play("tear");
                MarketUI.Instance.Toast("紙網破掉了！", MarketUI.Warning);
            }
            Invoke(nameof(End), 0.8f);
        }
    }

    protected override void OnClick(Ray ray)
    {
        if (ending) return;
        if (Physics.Raycast(ray, out RaycastHit hit, 10f, ~0, QueryTriggerInteraction.Ignore))
        {
            var target = fish.Find(f => f.t == hit.transform);
            if (target != null && Random.value < 0.75f)
            {
                caught++;
                fish.Remove(target);
                Pop(target.t.position, new Color(1f, 0.55f, 0.1f), 0.3f);
                Destroy(target.t.gameObject);
                paper -= 25f;
                AudioManager.PlayVaried("splash");
                MarketUI.Instance.Toast("撈到了！", MarketUI.Good);
            }
            else
            {
                paper -= target != null ? 30f : 12f;
                AudioManager.PlayVaried("splash", 0.5f);
                Pop(hit.point, new Color(0.6f, 0.85f, 1f), 0.25f);
                MarketUI.Instance.Toast(target != null ? "被牠溜走了！" : "撲空了…", MarketUI.Warning);
            }
        }
    }

    void End()
    {
        // 夜市常見規矩：沒撈到也會送一條
        string prize = caught > 0 ? $"金魚 ×{caught}" : "安慰獎：金魚 ×1";
        Finish(prize, caught > 0 ? $"撈到了 {caught} 條金魚！" : "一條都沒撈到…老闆還是送你一條");
    }
}
