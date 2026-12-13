using UnityEngine;

// 把面板放在玩家視線水平方向前方（不管玩家低頭或抬頭）
public static class PanelPlacement
{
    public static Pose InFront(Vector3 headPos, Vector3 headForward, float distance)
    {
        Vector3 flat = new Vector3(headForward.x, 0f, headForward.z);
        flat = flat.sqrMagnitude < 1e-4f ? Vector3.forward : flat.normalized;
        Vector3 pos = headPos + flat * distance;
        pos.y = headPos.y - 0.1f;
        return new Pose(pos, Quaternion.LookRotation(flat, Vector3.up));
    }
}
