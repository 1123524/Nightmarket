using UnityEngine;

// 食材區：點一下拿出一份新的食材
public class IngredientSource : MonoBehaviour, IClickable, IHoverInfo
{
    public FoodItem prefab;
    public string displayName;

    public void OnClick(DragController drag, Vector3 point)
    {
        var item = Instantiate(prefab, point, Quaternion.identity);
        drag.BeginDrag(item, null);
    }

    public string HoverText => displayName + "（點一下拿取）";
}
