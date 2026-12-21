using System.Collections.Generic;

// 熱門攤位的排隊隊伍（純邏輯）：每 SecondsPerCustomer 秒做完一位，第一位離開
public class StallQueue
{
    public const float SecondsPerCustomer = 8f;   // 原本 2.5 秒：客人要走過來，做太快隊伍會排空（使用者選方案 A）

    readonly int capacity;
    readonly List<int> ids = new List<int>();
    float timer;

    public StallQueue(int capacity) { this.capacity = capacity; }

    public int Count => ids.Count;
    public float ExtraWait => Count * SecondsPerCustomer;

    public bool TryJoin(int id)
    {
        if (ids.Count >= capacity || ids.Contains(id)) return false;
        ids.Add(id);
        return true;
    }

    public void Leave(int id)
    {
        int i = ids.IndexOf(id);
        if (i < 0) return;
        ids.RemoveAt(i);
        if (i == 0) timer = 0f;   // 換下一位從頭算
    }

    public int PositionOf(int id) => ids.IndexOf(id);
    public int? Front => ids.Count > 0 ? ids[0] : (int?)null;

    public int? Tick(float dt)
    {
        if (ids.Count == 0) { timer = 0f; return null; }
        timer += dt;
        if (timer < SecondsPerCustomer) return null;
        timer = 0f;
        int front = ids[0];
        ids.RemoveAt(0);
        return front;
    }
}
