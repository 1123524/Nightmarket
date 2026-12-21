using UnityEngine;

// 排隊的客人：從大牌樓外沿街走來 → 排隊、跟著往前 → 買到後沿同方向走到另一頭的大牌樓外，玩家看不到時才消失
// （和逛街的路人分開，路人不會被拉去排隊）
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

    void Awake() { animator = GetComponent<Animator>(); }

    public void Leave()
    {
        leaving = true;
        leavePath = MarketCrowd.LeavePath(spot);
        step = 0;
        if (animator) animator.SetTrigger("Happy");
    }

    void SetWalking(bool on) { if (animator) animator.SetBool("Walking", on); }

    bool MoveTo(Vector3 target)
    {
        Vector3 to = target - transform.position; to.y = 0f;
        float d = speed * Time.deltaTime;
        if (to.magnitude <= d) { transform.position = new Vector3(target.x, transform.position.y, target.z); return true; }
        transform.position += to.normalized * d;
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
            SetWalking(false);   // 到了大牌樓外：玩家還看著就先站著
            if (MarketCrowd.Hidden(transform.position)) Destroy(gameObject);
            return;
        }
        int p = spot.Queue.PositionOf(id);
        if (p < 0) { Leave(); return; }   // 被叫號了
        if (step < approach.Length)        // 還在路上
        {
            SetWalking(true);
            Follow(approach);
            return;
        }
        bool arrived = MoveTo(spot.SlotPosition(p));
        SetWalking(!arrived);
        spot.SetArrived(id, arrived);
        if (arrived)
            Face(p == 0 ? spot.CounterPoint - transform.position : spot.SlotPosition(p - 1) - transform.position, 0.1f);
    }

    void OnDestroy()
    {
        if (spot != null) { spot.Queue.Leave(id); spot.SetArrived(id, false); }
    }
}
