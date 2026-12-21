using UnityEngine;

// 單一路人：沿著一條單向路線走，走到終點（大牌樓外）且玩家看不到時才消失，換一個新的人進來
public class CrowdWalker : MonoBehaviour
{
    public MarketCrowd crowd;
    public Vector3[] route;
    public float speed = 1f;
    public float offset = 1f;    // 往行進方向右邊偏多少

    int next;
    public bool Waiting { get; private set; }   // 走到終點、等玩家視線移開
    Vector3 waitSpot;
    public Vector3 Direction                     // 目前往哪走（水平）
    {
        get { var d = Point(Mathf.Min(next, route.Length - 1), next - 1) - transform.position; d.y = 0f; return d.normalized; }
    }

    void OnEnable() => CrowdSpace.Add(transform);
    void OnDisable() => CrowdSpace.Remove(transform);

    public void Place(int segment, float t)
    {
        next = segment + 1;
        transform.position = Point(segment, segment) + (Point(next, segment) - Point(segment, segment)) * t;
        var d = Point(next, segment) - transform.position; d.y = 0f;
        if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(d);
    }

    // 路線上的點，加上靠右的偏移（依照那一段的方向）
    Vector3 Point(int i, int segment)
    {
        int a = Mathf.Clamp(segment, 0, route.Length - 2);
        Vector3 dir = (route[a + 1] - route[a]).normalized;
        Vector3 right = new Vector3(dir.z, 0f, -dir.x);
        return route[i] + right * offset;
    }

    void Face(Vector3 dir)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 0.15f);
    }

    void Update()
    {
        if (Waiting) { Wait(); return; }
        Vector3 target = Point(next, next - 1);
        Vector3 to = target - transform.position;
        to.y = 0f;
        float step = speed * Time.deltaTime;
        if (to.magnitude <= step)
        {
            if (next < route.Length - 1) { next++; return; }
            // 走到終點：在牌樓前左右 3 m 內挑一個位置，玩家看得到就站在那裡等，視線移開才消失
            // （好幾個人等的時候才不會疊在同一點）
            Waiting = true;
            Vector3 last = route[route.Length - 1] - route[route.Length - 2]; last.y = 0f;
            Vector3 across = new Vector3(last.z, 0f, -last.x).normalized;
            waitSpot = MarketLayout.ClampToWalkable(transform.position + across * Random.Range(-3f, 3f));
            Wait();
            return;
        }
        // 不要穿過別人：被推開、前面有人就慢下來；推完仍留在可以走的範圍
        var move = CrowdSpace.Steer(to.normalized, CrowdSpace.PushFor(transform), step);
        transform.position = MarketLayout.ClampToWalkable(transform.position + move);
        Face(to);
    }

    void Wait()
    {
        if (MarketCrowd.Hidden(transform.position)) { crowd.Respawn(this); return; }
        Vector3 toSpot = waitSpot - transform.position; toSpot.y = 0f;
        bool there = toSpot.magnitude < 0.1f;
        var animator = GetComponent<Animator>();
        if (animator) animator.SetBool("Walking", !there);
        float step = speed * Time.deltaTime;
        Vector3 move = there ? CrowdSpace.PushFor(transform) * step
                             : CrowdSpace.Steer(toSpot.normalized, CrowdSpace.PushFor(transform), Mathf.Min(step, toSpot.magnitude));
        transform.position = MarketLayout.ClampToWalkable(transform.position + move);
        if (!there) Face(toSpot);
    }
}
