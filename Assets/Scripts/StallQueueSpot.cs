using System.Collections.Generic;
using UnityEngine;

// 掛在熱門攤位上：櫃台前沿著街道排一列，路人會加入、往前移、買到後離開
public class StallQueueSpot : MonoBehaviour
{
    public const int Capacity = 6;
    public static readonly List<StallQueueSpot> All = new List<StallQueueSpot>();

    public StallQueue Queue { get; private set; } = new StallQueue(Capacity);

    // 第 i 格：櫃台前方往街道 0.9 m（櫃台前緣在攤位座標 z=1.3），沿街道每格 0.7 m
    public Vector3 SlotPosition(int i) => transform.TransformPoint(new Vector3(0.6f - 0.7f * i, 0f, 2.2f));
    public Vector3 CounterPoint => transform.TransformPoint(new Vector3(0.6f, 0f, 1.3f));

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Update() { Queue.Tick(Time.deltaTime); }   // 被放出來的人自己會發現（PositionOf == -1）
}
