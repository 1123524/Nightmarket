using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 逛夜市的人潮：從入口外或盡頭牌樓外出現，沿一條街單向走到另一頭消失，再從起點換一個人進來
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
        var model = characterModels[Random.Range(0, characterModels.Length)];
        var go = Instantiate(model);
        CrowdLook.Apply(model, go);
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

    // 單向路線：從入口外或盡頭牌樓外出現，沿一條街走到底，走出畫面就消失，不會折回來
    public static Vector3[][] Routes()
    {
        float plazaMid = MarketLayout.PlazaStartZ + MarketLayout.PlazaDepth / 2f;
        float frontZ = MarketLayout.EntranceZ - 5f, gateZ = MarketLayout.PlazaEndZ + 6f;
        var routes = new List<Vector3[]>();
        foreach (float x in new[] { MarketLayout.StreetAX, MarketLayout.StreetBX })
        {
            var up = new[]
            {
                new Vector3(x * 0.4f, 0, frontZ),        // 入口外
                new Vector3(x, 0, -4f),                  // 進街口
                new Vector3(x, 0, plazaMid),             // 街尾廣場
                new Vector3(x * 0.4f, 0, gateZ),         // 盡頭牌樓外
            };
            routes.Add(up);
            routes.Add(up.Reverse().ToArray());
        }
        return routes.ToArray();
    }

    void Start()
    {
        routes = Routes();
        for (int i = 0; i < count; i++) Spawn(true);

        // 熱門攤位開場就有 2–3 人在排
        foreach (var spot in StallQueueSpot.All)
            for (int n = Random.Range(2, 4); n > 0; n--)
                SpawnCustomer(spot, true);
    }

    CrowdWalker Spawn(bool anywhere)
    {
        var model = characterModels[Random.Range(0, characterModels.Length)];
        var go = Instantiate(model);
        CrowdLook.Apply(model, go);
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
