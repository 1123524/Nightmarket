using UnityEngine;

// 逛夜市的人潮：從入口、出口、盡頭廣場三個地方湧進來，沿著兩條街走，再從某個出口離開
public class MarketCrowd : MonoBehaviour
{
    public GameObject[] characterModels;
    public RuntimeAnimatorController controller;
    public float characterScale = 1f;
    public int count = 24;

    Vector3[][] routes;
    readonly System.Collections.Generic.List<CrowdWalker> walkers = new System.Collections.Generic.List<CrowdWalker>();
    float refillTimer;

    public const int MinQueue = 3;          // 熱門攤位至少排這麼多人
    public const float RefillRadius = 10f;  // 從多遠內找路人來補

    // 一個攤位每 2.5 秒做完一位，24 個路人隨機經過補不上，所以人太少時主動找附近路人去排
    void Update()
    {
        refillTimer -= Time.deltaTime;
        if (refillTimer > 0f) return;
        refillTimer = 1f;
        foreach (var spot in StallQueueSpot.All)
        {
            if (spot.Queue.Count >= MinQueue) continue;
            CrowdWalker best = null;
            float bestD = RefillRadius;
            foreach (var w in walkers)
            {
                if (!w.Free) continue;
                float d = Vector3.Distance(w.transform.position, spot.SlotPosition(spot.Queue.Count));
                if (d < bestD) { bestD = d; best = w; }
            }
            if (best != null) best.JoinQueue(spot);
        }
    }

    void Start()
    {
        float plazaMid = MarketLayout.PlazaStartZ + MarketLayout.PlazaDepth / 2f;
        var front = new Vector3(0, 0, MarketLayout.EntranceZ - 5f);   // 入口廣場外
        var frontMid = new Vector3(0, 0, -6f);                        // 入口廣場中間
        var aIn = new Vector3(MarketLayout.StreetAX, 0, -4f);
        var bOut = new Vector3(MarketLayout.StreetBX, 0, -4f);
        var aTop = new Vector3(MarketLayout.StreetAX, 0, plazaMid);
        var bTop = new Vector3(MarketLayout.StreetBX, 0, plazaMid);
        var mid = new Vector3(0, 0, plazaMid);
        var gate = new Vector3(0, 0, MarketLayout.PlazaEndZ + 6f);

        routes = new[]
        {
            new[] { front, frontMid, aIn, aTop, bTop, bOut, frontMid, front },   // 入口 → 美食街 → 廣場 → 老街 → 回入口
            new[] { front, frontMid, aIn, aTop, mid, gate },                      // 入口 → 美食街 → 從盡頭廣場離開
            new[] { gate, mid, bTop, bOut, frontMid, front },                     // 從盡頭廣場進來 → 老街 → 從入口離開
            new[] { gate, mid, aTop, aIn, frontMid, front },                      // 從盡頭廣場進來 → 美食街
            new[] { front, frontMid, bOut, bTop, aTop, aIn, frontMid, front },    // 反方向逛一圈
            new[] { front, frontMid, aIn, frontMid, bOut, bTop, mid, gate },      // 在入口廣場晃一下再逛老街
        };

        for (int i = 0; i < count; i++) Spawn(true);

        // 熱門攤位開場就有 2–3 人在排（另外加，不佔逛街人數）
        foreach (var spot in StallQueueSpot.All)
            for (int n = Random.Range(2, 4); n > 0; n--)
                Spawn(true).JoinQueueNow(spot);
    }

    CrowdWalker Spawn(bool anywhere)
    {
        var go = Instantiate(characterModels[Random.Range(0, characterModels.Length)]);
        go.transform.localScale = Vector3.one * characterScale * Random.Range(0.92f, 1.08f);
        var animator = go.GetComponent<Animator>();
        if (animator == null) animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.SetBool("Walking", true);

        var w = go.AddComponent<CrowdWalker>();
        walkers.Add(w);
        w.crowd = this;
        w.route = routes[Random.Range(0, routes.Length)];
        w.speed = Random.Range(0.8f, 1.3f);
        w.offset = Random.Range(0.4f, 2.1f);   // 靠右走，比較不會迎面撞上
        animator.speed = w.speed / 1.1f;
        w.Place(anywhere ? Random.Range(0, w.route.Length - 1) : 0, anywhere ? Random.value : 0f);
        return w;
    }

    public void Respawn(CrowdWalker w)
    {
        walkers.Remove(w);
        Destroy(w.gameObject);
        Spawn(false);
    }
}
