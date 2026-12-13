using UnityEngine;

// 可以把食物放上去的東西（工作台、客人、垃圾桶）
public interface IDropTarget
{
    bool TryDrop(FoodItem item);
}
