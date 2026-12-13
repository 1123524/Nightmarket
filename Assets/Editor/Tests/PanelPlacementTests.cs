using NUnit.Framework;
using UnityEngine;

public class PanelPlacementTests
{
    [Test] public void InFront_LookingDown_StaysLevel()
    {
        var p = PanelPlacement.InFront(new Vector3(0, 1.6f, 0), new Vector3(0, -0.9f, 0.1f).normalized, 1.4f);
        Assert.AreEqual(1.5f, p.position.y, 1e-4);
        Assert.AreEqual(1.4f, p.position.z, 1e-3);
    }

    [Test] public void InFront_StraightDown_FallsBackToForward()
    {
        var p = PanelPlacement.InFront(new Vector3(0, 1.6f, 0), Vector3.down, 1.4f);
        Assert.AreEqual(1.4f, p.position.z, 1e-3);
        Assert.AreEqual(0f, p.position.x, 1e-3);
    }

    [Test] public void InFront_PanelFacesAwayFromViewer()   // world-space canvas 的正面要朝玩家：canvas +z 和視線同方向
    {
        var p = PanelPlacement.InFront(Vector3.zero, Vector3.right, 1f);
        Assert.Greater(Vector3.Dot(p.rotation * Vector3.forward, Vector3.right), 0.999f);
    }
}
