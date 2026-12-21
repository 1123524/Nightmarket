using NUnit.Framework;
using UnityEngine;

// 使用者（12/21）：人物跟人物會穿過去。每個人看身邊 0.7 m 內的人，被推開（往旁邊讓、前面有人就慢下來）
public class CrowdSpaceTests
{
    [Test] public void Push_NoOneNearby_IsZero() =>
        Assert.AreEqual(Vector3.zero, CrowdSpace.Push(Vector3.zero, new[] { new Vector3(3f, 0, 0) }, 0));

    [Test] public void Push_PointsAwayFromNeighbour()
    {
        var p = CrowdSpace.Push(Vector3.zero, new[] { new Vector3(0.3f, 0, 0) }, 0);
        Assert.Less(p.x, 0f);
        Assert.AreEqual(0f, p.y, 1e-5f);
    }

    [Test] public void Push_CloserIsStronger()
    {
        float near = CrowdSpace.Push(Vector3.zero, new[] { new Vector3(0.2f, 0, 0) }, 0).magnitude;
        float far = CrowdSpace.Push(Vector3.zero, new[] { new Vector3(0.6f, 0, 0) }, 0).magnitude;
        Assert.Greater(near, far);
    }

    // 完全疊在一起時也要推得開（方向依 seed 固定，不會兩人往同一邊）
    [Test] public void Push_ExactOverlap_StillPushes() =>
        Assert.Greater(CrowdSpace.Push(Vector3.zero, new[] { Vector3.zero }, 7).magnitude, 0f);

    // 前面有人：往前的量要變少（不會硬穿過去）
    [Test] public void Steer_SlowsWhenSomeoneAhead()
    {
        var free = CrowdSpace.Steer(Vector3.forward, Vector3.zero, 1f);
        var blocked = CrowdSpace.Steer(Vector3.forward, CrowdSpace.Push(Vector3.zero, new[] { new Vector3(0, 0, 0.35f) }, 0), 1f);
        Assert.Less(Vector3.Dot(blocked, Vector3.forward), Vector3.Dot(free, Vector3.forward));
    }
}
