using UnityEngine;

// 逛夜市的人潮：從入口、出口、盡頭廣場三個地方湧進來，沿著兩條街走，再從某個出口離開
public class MarketCrowd : MonoBehaviour
{
    public GameObject[] characterModels;
    public RuntimeAnimatorController controller;
    public float characterScale = 1f;
    public int count = 24;

    Vector3[][] routes;
    float queueTimer;
    int nextCustomerId;

    public const int MinQueue = 2, MaxQueue = 4;   // 熱門攤位隊伍維持在 2–4 人
    public const float CustomerInterval = 3f;      // 太少人時，每 3 秒走來一位新客人

    // 排隊客人：和逛街路人分開產生，買完就沿街走掉
    void Update()
    {
        queueTimer -= Time.deltaTime;
        if (queueTimer > 0f) return;
        queueTimer = CustomerInterval;
        foreach (var spot in StallQueueSpot.All)
            if (spot.Queue.Count < Random.Range(MinQueue, MaxQueue + 1)) SpawnCustomer(spot, false);
    }

    void SpawnCustomer(StallQueueSpot spot, bool alreadyInLine)
    {
        int id = ++nextCustomerId;
        if (!spot.Queue.TryJoin(id)) return;
        var go = Instantiate(characterModels[Random.Range(0, characterModels.Length)]);
        go.transform.localScale = Vector3.one * characterScale * Random.Range(0.92f, 1.08f);
        var animator = go.GetComponent<Animator>() ?? go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        var c = go.AddComponent<QueueCustomer>();
        c.spot = spot;
        c.id = id;
        c.speed = Random.Range(0.9f, 1.2f);
        go.transform.position = alreadyInLine ? spot.SlotPosition(spot.Queue.PositionOf(id)) : spot.EntryPoint;
        go.transform.rotation = Quaternion.LookRotation(spot.SlotPosition(0) - spot.EntryPoint);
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

        // 熱門攤位開場就有 2–3 人在排
        foreach (var spot in StallQueueSpot.All)
            for (int n = Random.Range(2, 4); n > 0; n--)
                SpawnCustomer(spot, true);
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
        Destroy(w.gameObject);
        Spawn(false);
    }
}
