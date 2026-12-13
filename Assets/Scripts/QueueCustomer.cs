using UnityEngine;

// 排隊的客人：從街上走過來排隊 → 跟著隊伍往前 → 買到後沿著街走掉、消失
// （和逛街的路人分開，路人不會被拉去排隊）
public class QueueCustomer : MonoBehaviour
{
    public StallQueueSpot spot;
    public int id;
    public float speed = 1.1f;

    Animator animator;
    Vector3 exit;
    bool leaving;

    void Awake() { animator = GetComponent<Animator>(); }

    public void Leave(Vector3 exitPoint)
    {
        leaving = true;
        exit = exitPoint;
        if (animator) animator.SetTrigger("Happy");
    }

    void SetWalking(bool on) { if (animator) animator.SetBool("Walking", on); }

    bool MoveTo(Vector3 target)
    {
        Vector3 to = target - transform.position; to.y = 0f;
        float step = speed * Time.deltaTime;
        if (to.magnitude <= step) { transform.position = new Vector3(target.x, transform.position.y, target.z); return true; }
        transform.position += to.normalized * step;
        Face(to, 0.15f);
        return false;
    }

    void Face(Vector3 dir, float t)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), t);
    }

    void Update()
    {
        if (leaving)
        {
            SetWalking(true);
            if (MoveTo(exit)) Destroy(gameObject);
            return;
        }
        int p = spot.Queue.PositionOf(id);
        if (p < 0) { Leave(spot.ExitPoint); return; }   // 被叫號了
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
