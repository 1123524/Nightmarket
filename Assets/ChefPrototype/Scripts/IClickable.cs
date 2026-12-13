using UnityEngine;

// 可以點擊的東西（食材區、飲料機）
public interface IClickable
{
    void OnClick(DragController drag, Vector3 point);
}
