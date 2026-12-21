using System.Collections.Generic;
using UnityEngine;

// 掛在熱門攤位上：櫃台前沿著街道排一列。排隊的客人由 MarketCrowd 產生（QueueCustomer）
public class StallQueueSpot : MonoBehaviour
{
    public const int Capacity = 6;
    public static readonly List<StallQueueSpot> All = new List<StallQueueSpot>();

    public StallQueue Queue { get; private set; } = new StallQueue(Capacity);
    public int Approaching;      // 已經派出來、還在路上走向隊尾的客人（不算進隊伍，但派人時要算，免得派太多）
    public bool invisibleLine;   // 不放排隊客人模型：隊伍只存在數字裡（玩家點餐一樣要等前面的人）
    int nextVirtualId = 1000000;
    readonly HashSet<int> arrived = new HashSet<int>();

    // 第 i 格：櫃台前方往街道 0.9 m（櫃台前緣在攤位座標 z=1.3），沿街道每格 0.7 m
    public Vector3 SlotPosition(int i) => transform.TransformPoint(new Vector3(0.6f - 0.7f * i, 0f, 2.2f));
    public Vector3 CounterPoint => transform.TransformPoint(new Vector3(0.6f, 0f, 1.3f));
    // 客人從隊尾那頭的街上走來，買完往另一頭走掉（都在同一條街上，不會穿過攤位）
    public Vector3 EntryPoint => transform.TransformPoint(new Vector3(-0.7f * Capacity - 5f, 0f, 3.4f));
    public Vector3 ExitPoint => transform.TransformPoint(new Vector3(9f, 0f, 3.4f));

    public void SetArrived(int id, bool on) { if (on) arrived.Add(id); else arrived.Remove(id); }

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    // 第一位真的站到櫃台前才開始做，不會走到一半就被叫號
    void Update()
    {
        if (invisibleLine)
        {
            while (Queue.Count < MarketCrowd.MinQueue + (nextVirtualId % 3)) Queue.TryJoin(nextVirtualId++);   // 維持 2–4 人
            Queue.Tick(Time.deltaTime);
            return;
        }
        var front = Queue.Front;
        if (front.HasValue && arrived.Contains(front.Value)) Queue.Tick(Time.deltaTime);
    }
}
