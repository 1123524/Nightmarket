using UnityEngine;

// 單一路人：沿著一條路線走，走完就離開，換一個新的人進來
// 經過熱門攤位時有機會去排隊，買到後回到原本的路線
public class CrowdWalker : MonoBehaviour
{
    public const float JoinChance = 0.4f;
    public const float JoinDistance = 2f;

    public MarketCrowd crowd;
    public Vector3[] route;
    public float speed = 1f;
    public float offset = 1f;    // 往行進方向右邊偏多少

    static int nextId;
    readonly int id = ++nextId;
    int next;
    Animator animator;
    StallQueueSpot queueSpot;      // 正在排的攤位
    StallQueueSpot lastConsidered; // 這次經過已經考慮過的攤位（每經過一次只擲一次骰子）
    Vector3 resume;                // 排完回到哪裡
    bool returning;

    public bool InQueue => queueSpot != null;
    public bool Free => queueSpot == null && !returning;

    // 走過去排隊（人潮管理員找人補隊伍時用）
    public bool JoinQueue(StallQueueSpot spot)
    {
        if (!Free || !spot.Queue.TryJoin(id)) return false;
        queueSpot = spot;
        resume = transform.position;
        return true;
    }

    void Awake() { animator = GetComponent<Animator>(); }

    public void Place(int segment, float t)
    {
        next = segment + 1;
        transform.position = Point(segment, segment) + (Point(next, segment) - Point(segment, segment)) * t;
        var d = Point(next, segment) - transform.position; d.y = 0f;
        if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(d);
    }

    // 開場直接站在隊伍裡
    public bool JoinQueueNow(StallQueueSpot spot)
    {
        if (!spot.Queue.TryJoin(id)) return false;
        queueSpot = spot;
        resume = transform.position;
        transform.position = spot.SlotPosition(spot.Queue.PositionOf(id));
        return true;
    }

    // 路線上的點，加上靠右的偏移（依照那一段的方向）
    Vector3 Point(int i, int segment)
    {
        int a = Mathf.Clamp(segment, 0, route.Length - 2);
        Vector3 dir = (route[a + 1] - route[a]).normalized;
        Vector3 right = new Vector3(dir.z, 0f, -dir.x);
        return route[i] + right * offset;
    }

    void Face(Vector3 dir, float t = 0.15f)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), t);
    }

    void SetWalking(bool on) { if (animator) animator.SetBool("Walking", on); }

    // 往目標走一步，到了回傳 true
    bool MoveTo(Vector3 target)
    {
        Vector3 to = target - transform.position; to.y = 0f;
        float step = speed * Time.deltaTime;
        if (to.magnitude <= step) { transform.position = new Vector3(target.x, transform.position.y, target.z); return true; }
        transform.position += to.normalized * step;
        Face(to);
        return false;
    }

    void Update()
    {
        if (queueSpot != null) { QueueUpdate(); return; }
        if (returning)
        {
            SetWalking(true);
            if (MoveTo(resume)) returning = false;
            return;
        }
        ConsiderQueues();

        Vector3 target = Point(next, next - 1);
        Vector3 to = target - transform.position;
        to.y = 0f;
        float step = speed * Time.deltaTime;
        if (to.magnitude <= step)
        {
            next++;
            if (next >= route.Length) { crowd.Respawn(this); return; }
            return;
        }
        transform.position += to.normalized * step;
        Face(to);
    }

    void ConsiderQueues()
    {
        foreach (var spot in StallQueueSpot.All)
        {
            Vector3 d = spot.SlotPosition(spot.Queue.Count) - transform.position; d.y = 0f;
            if (d.magnitude > JoinDistance) { if (spot == lastConsidered) lastConsidered = null; continue; }
            if (spot == lastConsidered) continue;
            lastConsidered = spot;
            if (Random.value < JoinChance) JoinQueue(spot);
            return;
        }
    }

    void QueueUpdate()
    {
        int p = queueSpot.Queue.PositionOf(id);
        if (p < 0)
        {
            // 買到了：點個頭，回到原本的路線
            queueSpot = null;
            returning = true;
            if (animator) animator.SetTrigger("Happy");
            return;
        }
        bool arrived = MoveTo(queueSpot.SlotPosition(p));
        SetWalking(!arrived);
        if (arrived)
            Face(p == 0 ? queueSpot.CounterPoint - transform.position : queueSpot.SlotPosition(p - 1) - transform.position, 0.1f);
    }

    void OnDestroy()
    {
        if (queueSpot != null) queueSpot.Queue.Leave(id);
    }
}
