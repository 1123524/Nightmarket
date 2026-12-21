using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 逛夜市的人潮：從入口或盡頭的大牌樓外走進來，沿一條街單向走到另一頭的大牌樓外消失。
// 只在玩家看不到的地方出現或消失（牌樓外 2–3 m 地面就沒了，沒辦法靠距離藏起來）
public class MarketCrowd : MonoBehaviour
{
    public GameObject[] characterModels;
    public RuntimeAnimatorController controller;
    public float characterScale = 1f;
    public int count = 24;

    Vector3[][] routes;
    float queueTimer;
    int nextCustomerId;
    int pendingWalkers;
    public static int Recruited, SentFromGate, NoCandidate;   // 統計（SmokePlay 用）
    float spawnTimer;
    public const float SpawnGap = 0.8f;

    public const int MinQueue = 2, MaxQueue = 4;   // 熱門攤位隊伍維持在 2–4 人
    public const float CustomerInterval = 1.5f;    // 隊伍不夠人時，每 1.5 秒找一位客人（要比每位 8 秒的做菜速度快）
    public const int MaxApproaching = 5;
    public const float HideDistance = 40f;         // 40 m 外的人很小，出現消失看不出來

    static float FrontZ => MarketLayout.EntranceZ - 2f;    // 入口大牌樓外（還在地面上）
    static float GateZ => MarketLayout.PlazaEndZ + 2f;     // 盡頭大牌樓外
    static float PlazaMid => MarketLayout.PlazaStartZ + MarketLayout.PlazaDepth / 2f;
    const float StreetMouthZ = -4f;                         // 街口

    public static bool HiddenInViewport(Vector3 vp) =>
        vp.z <= 0f || vp.z > HideDistance || vp.x < -0.15f || vp.x > 1.15f || vp.y < -0.15f || vp.y > 1.15f;

    // 玩家現在看不到這個位置（以人的胸口高度判斷）
    public static bool Hidden(Vector3 p)
    {
        var cam = Camera.main;
        if (cam == null) return true;
        return HiddenInViewport(cam.WorldToViewportPoint(p + Vector3.up * 1.2f));
    }

    static Vector3 EntranceEnd(float x) => new Vector3(x * 0.4f, 0, FrontZ);
    static Vector3 GateEnd(float x) => new Vector3(x * 0.4f, 0, GateZ);

    // 單向路線：每條街各兩個方向
    public static Vector3[][] Routes()
    {
        var routes = new List<Vector3[]>();
        foreach (float x in new[] { MarketLayout.StreetAX, MarketLayout.StreetBX })
        {
            var up = new[] { EntranceEnd(x), new Vector3(x, 0, StreetMouthZ), new Vector3(x, 0, PlazaMid), GateEnd(x) };
            routes.Add(up);
            routes.Add(up.Reverse().ToArray());
        }
        return routes.ToArray();
    }

    static float StreetX(StallQueueSpot spot) =>
        Mathf.Abs(spot.transform.position.x - MarketLayout.StreetAX) < Mathf.Abs(spot.transform.position.x - MarketLayout.StreetBX)
            ? MarketLayout.StreetAX : MarketLayout.StreetBX;

    // 排隊客人從隊尾那頭的大牌樓外沿街走來，最後一點是 EntryPoint
    public static Vector3[] ApproachPath(StallQueueSpot spot)
    {
        float x = StreetX(spot);
        var entry = spot.EntryPoint;
        bool fromEntrance = entry.z < spot.transform.position.z;
        var path = new List<Vector3>();
        if (fromEntrance)
        {
            path.Add(EntranceEnd(x));
            if (entry.z > StreetMouthZ + 0.5f) path.Add(new Vector3(x, 0, StreetMouthZ));
        }
        else
        {
            path.Add(GateEnd(x));
            path.Add(new Vector3(x, 0, PlazaMid));
        }
        path.Add(new Vector3(x, 0, entry.z));
        path.Add(entry);
        return path.ToArray();
    }

    // 買完從 ExitPoint 繼續往同一個方向走，走出另一頭的大牌樓
    public static Vector3[] LeavePath(StallQueueSpot spot)
    {
        float x = StreetX(spot);
        var exit = spot.ExitPoint;
        bool towardGate = exit.z > spot.transform.position.z;
        var path = new List<Vector3> { new Vector3(x, 0, exit.z) };
        if (towardGate)
        {
            path.Add(new Vector3(x, 0, PlazaMid));
            path.Add(GateEnd(x));
        }
        else
        {
            if (exit.z > StreetMouthZ + 0.5f) path.Add(new Vector3(x, 0, StreetMouthZ));
            path.Add(EntranceEnd(x));
        }
        return path.ToArray();
    }

    // 路過的路人能不能直接加入這個隊伍（同一條街）：
    // 往隊伍方向走、在隊尾前 2–35 m；或從對面走過來、還沒走過隊尾、離隊尾 35 m 內（沿隊伍走到隊尾）
    public static bool CanJoinFrom(Vector3 pos, Vector3 dir, StallQueueSpot spot)
    {
        Vector3 entry = spot.EntryPoint, queueDir = (spot.ExitPoint - entry).normalized;
        if (Mathf.Abs(pos.x - StreetX(spot)) > MarketLayout.WalkHalfWidth) return false;
        float along = Vector3.Dot(dir, queueDir);
        float ahead = Vector3.Dot(entry - pos, queueDir);   // 正：還在隊尾前面（上游）
        if (along > 0.7f) return ahead >= 2f && ahead <= 35f;
        if (along < -0.7f) return ahead < 0f && ahead >= -35f;
        return false;
    }

    // 找一個路過的路人去排隊；他離開路人行列後，從大牌樓外補一個新的路人
    bool RecruitWalker(StallQueueSpot spot)
    {
        foreach (var w in FindObjectsOfType<CrowdWalker>())
        {
            if (w.Waiting || !CanJoinFrom(w.transform.position, w.Direction, spot)) continue;
            var go = w.gameObject;
            float speed = w.speed;
            DestroyImmediate(w);
            pendingWalkers++;
            var c = go.AddComponent<QueueCustomer>();
            c.speed = speed;
            c.Begin(spot, ++nextCustomerId, new[] { spot.EntryPoint });
            Recruited++;
            return true;
        }
        NoCandidate++;
        return false;
    }

    void Update()
    {
        // 走掉的路人：等到某條路線的起點在玩家視線外，再從那裡補一個新的人。
        // 一次只補一個、間隔 0.8 秒，不然玩家看著起點太久，之後會一整群同時冒出來
        spawnTimer -= Time.deltaTime;
        if (pendingWalkers > 0 && spawnTimer <= 0f)
        {
            var route = routes[Random.Range(0, routes.Length)];
            if (Hidden(route[0]) && Spawn(route, false)) { pendingWalkers--; spawnTimer = SpawnGap; }
        }

        queueTimer -= Time.deltaTime;
        if (queueTimer > 0f) return;
        queueTimer = CustomerInterval;
        foreach (var spot in StallQueueSpot.All)
            // 隊伍不到 2–4 人就再派一位；路上最多同時 3 位，免得之後一口氣全到、超過 6 人
            if (spot.Queue.Count < MaxQueue && spot.Approaching < MaxApproaching)
                // 附近沒有路人經過，才從大牌樓外派一位（要走很久，路上已經有人就先不派）
                if (!RecruitWalker(spot) && spot.Approaching == 0) SpawnCustomer(spot, false);
    }

    GameObject NewPerson()
    {
        var model = characterModels[Random.Range(0, characterModels.Length)];
        var go = Instantiate(model);
        CrowdLook.Apply(model, go);
        var animator = go.GetComponent<Animator>() ?? go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        return go;
    }

    void SpawnCustomer(StallQueueSpot spot, bool alreadyInLine)
    {
        var approach = ApproachPath(spot);
        if (!alreadyInLine && !Hidden(approach[0])) return;   // 起點被玩家看著，下次再派
        if (alreadyInLine && spot.Queue.Count >= StallQueueSpot.Capacity) return;
        int id = ++nextCustomerId;
        var go = NewPerson();
        var c = go.AddComponent<QueueCustomer>();
        if (!c.Begin(spot, id, alreadyInLine ? new Vector3[0] : approach)) { Destroy(go); return; }
        c.speed = Random.Range(0.9f, 1.2f);
        if (!alreadyInLine) SentFromGate++;
        go.GetComponent<Animator>().speed = c.speed / 1.1f;
        go.transform.position = alreadyInLine ? spot.SlotPosition(spot.Queue.PositionOf(id)) : approach[0];
        go.transform.rotation = Quaternion.LookRotation(alreadyInLine ? spot.CounterPoint - go.transform.position : approach[1] - approach[0]);
    }

    void Start()
    {
        routes = Routes();
        for (int i = 0; i < count; i++) Spawn(routes[Random.Range(0, routes.Length)], true);

        // 熱門攤位開場就有 2–3 人在排
        foreach (var spot in StallQueueSpot.All)
            for (int n = Random.Range(2, 4); n > 0; n--)
                SpawnCustomer(spot, true);
    }

    // 回傳 false：實際出現的位置（靠右偏移後）會被玩家看到，取消這次
    bool Spawn(Vector3[] route, bool anywhere)
    {
        var go = NewPerson();
        var animator = go.GetComponent<Animator>();
        animator.SetBool("Walking", true);

        var w = go.AddComponent<CrowdWalker>();
        w.crowd = this;
        w.route = route;
        w.speed = Random.Range(0.8f, 1.3f);
        w.offset = Random.Range(0.4f, 2.1f);   // 靠右走，比較不會迎面撞上
        animator.speed = w.speed / 1.1f;
        // 開場時散在路線中段（不放在起點終點，免得一開始就有人站在牌樓外等）
        w.Place(anywhere ? Random.Range(1, w.route.Length - 2) : 0, anywhere ? Random.value : 0f);
        if (!anywhere && !Hidden(go.transform.position)) { DestroyImmediate(go); return false; }
        return true;
    }

    public void Respawn(CrowdWalker w)
    {
        Destroy(w.gameObject);
        pendingWalkers++;
    }
}
