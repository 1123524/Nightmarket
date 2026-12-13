using UnityEngine;

// 單一路人：沿著一條路線走，走完就離開，換一個新的人進來
public class CrowdWalker : MonoBehaviour
{
    public MarketCrowd crowd;
    public Vector3[] route;
    public float speed = 1f;
    public float offset = 1f;    // 往行進方向右邊偏多少

    int next;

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
}
