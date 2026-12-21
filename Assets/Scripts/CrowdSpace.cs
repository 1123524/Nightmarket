using System.Collections.Generic;
using UnityEngine;

// 人跟人不要穿過去：每個人看身邊 Radius 內的人，被推開——往旁邊讓，前面有人就慢下來。
// 路人和排隊客人都登記在這裡；站著排隊的人不會被推，只有走路的人會讓
public static class CrowdSpace
{
    public const float Radius = 0.7f;
    static readonly List<Transform> people = new List<Transform>();
    static readonly List<Vector3> buffer = new List<Vector3>();

    public static void Add(Transform t) { if (!people.Contains(t)) people.Add(t); }
    public static void Remove(Transform t) => people.Remove(t);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => people.Clear();

    // 周圍的人把 pos 往外推的方向和強度（水平；越近越強，最大約 1）
    public static Vector3 Push(Vector3 pos, IEnumerable<Vector3> others, int seed)
    {
        Vector3 sum = Vector3.zero;
        foreach (var o in others)
        {
            Vector3 d = pos - o; d.y = 0f;
            float dist = d.magnitude;
            if (dist >= Radius) continue;
            // 完全疊在一起：依 seed 往固定的一邊推，兩人不會往同一邊
            Vector3 away = dist > 1e-4f ? d / dist : Quaternion.Euler(0, (seed * 137) % 360, 0) * Vector3.right;
            sum += away * (Radius - dist) / Radius;
        }
        return Vector3.ClampMagnitude(sum, 1f);
    }

    public static Vector3 PushFor(Transform self)
    {
        buffer.Clear();
        Vector3 p = self.position;
        foreach (var t in people)
        {
            if (t == null || t == self) continue;
            Vector3 d = t.position - p;
            if (d.x * d.x + d.z * d.z < Radius * Radius) buffer.Add(t.position);
        }
        return buffer.Count == 0 ? Vector3.zero : Push(p, buffer, self.GetInstanceID());
    }

    // 這一步要怎麼走：dir 是想去的方向，push 是被推的量。
    // 前面有人（push 跟 dir 反向）就放慢，往旁邊的推力變成側移
    public static Vector3 Steer(Vector3 dir, Vector3 push, float step)
    {
        float block = Mathf.Clamp01(-Vector3.Dot(push, dir));
        Vector3 side = push - dir * Vector3.Dot(push, dir);
        // 正面擋住、旁邊沒推力時，自己往右邊讓（靠右走）
        if (block > 0.2f && side.sqrMagnitude < 0.01f) side = new Vector3(dir.z, 0f, -dir.x) * block;
        return dir * step * (1f - 0.8f * block) + side * step * 1.5f;
    }
}
