using UnityEngine;

// 垃圾桶
public class TrashBin : MonoBehaviour, IDropTarget, IHoverInfo
{
    public bool TryDrop(FoodItem item)
    {
        FloatingText.Spawn("丟掉了", transform.position + Vector3.up * 0.6f, FloatingText.Neutral);
        Destroy(item.gameObject);
        return true;
    }

    public string HoverText => "垃圾桶（焦掉的丟這裡）";
}
