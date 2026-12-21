using UnityEngine;

// 排隊的客人：從大牌樓外沿街走來 → 走到隊尾才加入隊伍、跟著往前 → 買到後沿同方向走到另一頭的大牌樓外，玩家看不到時才消失
// （還在路上的不算進隊伍，玩家點餐時「前面還有 N 位」才會跟眼前看到的一樣；和逛街的路人分開）
public class QueueCustomer : MonoBehaviour
{
    public StallQueueSpot spot;
    public int id;
    public float speed = 1.1f;
    public Vector3[] approach = new Vector3[0];   // 走來排隊的路（最後一點是隊尾那頭的 EntryPoint）

    Animator animator;
    Vector3[] leavePath;
    int step;
    bool leaving;
    bool joined;      // 已經在隊伍裡
    bool onTheWay;    // 還在路上（算在 spot.Approaching 裡）

    // approach 是空的：開場就排好，直接加入隊伍；否則先走過來，到隊尾才加入。回傳 false：隊伍滿了
    public bool Begin(StallQueueSpot spot, int id, Vector3[] approach)
    {
        this.spot = spot;
        this.id = id;
        this.approach = approach;
        if (approach.Length == 0) return joined = spot.Queue.TryJoin(id);
        onTheWay = true;
        spot.Approaching++;
        return true;
    }

    void Arrive()
    {
        if (!onTheWay) return;
        onTheWay = false;
        spot.Approaching--;
    }

    void Awake() { animator = GetComponent<Animator>(); }
    public string State => leaving ? (step >= (leavePath?.Length ?? 0) ? "custWaitEnd" : "custLeaving") : joined ? "inLine" : "custComing";
    void OnEnable() => CrowdSpace.Add(transform);
    void OnDisable() => CrowdSpace.Remove(transform);

    public void Leave()
    {
        leaving = true;
        leavePath = MarketCrowd.LeavePath(spot);
        step = 0;
        if (animator) animator.SetTrigger("Happy");
    }

    void SetWalking(bool on) { if (animator) animator.SetBool("Walking", on); }

    // avoid：走路時閃開別人；走進自己在隊伍裡的格子時不閃（不然會被前後排隊的人推得停不下來）
    bool MoveTo(Vector3 target, bool avoid = true)
    {
        Vector3 to = target - transform.position; to.y = 0f;
        float d = speed * Time.deltaTime;
        if (to.magnitude <= d) { transform.position = new Vector3(target.x, transform.position.y, target.z); return true; }
        var move = avoid ? CrowdSpace.Steer(to.normalized, CrowdSpace.PushFor(transform), d) : to.normalized * d;
        transform.position += move;   // 不夾在可走範圍內：隊伍的格子緊貼攤位，可能在範圍邊緣外
        Face(to, 0.15f);
        return false;
    }

    void Face(Vector3 dir, float t)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), t);
    }

    // 沿著一串點走；走完回傳 true
    bool Follow(Vector3[] path)
    {
        if (step >= path.Length) return true;
        if (MoveTo(path[step])) step++;
        return step >= path.Length;
    }

    void Update()
    {
        if (leaving)
        {
            if (!Follow(leavePath)) { SetWalking(true); return; }
            SetWalking(false);   // 到了大牌樓外：玩家還看著就先站著（跟其他等的人互相讓開）
            transform.position += CrowdSpace.PushFor(transform) * speed * Time.deltaTime;
            if (MarketCrowd.Hidden(transform.position)) Destroy(gameObject);
            return;
        }
        if (!joined)   // 還在路上：走到隊尾才加入（隊伍剛好滿了就直接走過去）
        {
            SetWalking(true);
            if (!Follow(approach)) return;
            Arrive();
            joined = spot.Queue.TryJoin(id);
            if (!joined) { Leave(); return; }
        }
        int p = spot.Queue.PositionOf(id);
        if (p < 0) { Leave(); return; }   // 被叫號了
        // 排隊順序是「誰先走到隊尾」，走進格子的途中前面的人可能還沒到位，所以也要閃；最後 0.8 m 不閃，才停得進格子
        var slot = spot.SlotPosition(p);
        Vector3 toSlot = slot - transform.position; toSlot.y = 0f;
        bool arrived = MoveTo(slot, avoid: toSlot.magnitude > 0.8f);
        SetWalking(!arrived);
        spot.SetArrived(id, arrived);
        if (arrived)
            Face(p == 0 ? spot.CounterPoint - transform.position : spot.SlotPosition(p - 1) - transform.position, 0.1f);
    }

    void OnDestroy()
    {
        if (spot == null) return;
        Arrive();
        spot.Queue.Leave(id);
        spot.SetArrived(id, false);
    }
}
