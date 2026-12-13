using UnityEngine;

// 有固定擺放位置的工作台
public class ItemHolder : MonoBehaviour, IDropTarget, IHoverInfo
{
    public string displayName = "Counter";
    public Transform[] slots;
    public FoodType[] accepts = new FoodType[0];   // 空的代表什麼都可以放

    protected FoodItem[] items;

    protected virtual void Awake()
    {
        items = new FoodItem[slots.Length];
    }

    public virtual bool Accepts(FoodItem item) =>
        accepts.Length == 0 || System.Array.IndexOf(accepts, item.type) >= 0;

    public bool TryDrop(FoodItem item)
    {
        if (!Accepts(item))
        {
            FloatingText.Spawn("這裡不能放" + FoodItem.NameOf(item.type), transform.position + Vector3.up * 0.4f, FloatingText.Warning);
            return false;
        }
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                Place(item, i);
                return true;
            }
        }
        FloatingText.Spawn("滿了！", transform.position + Vector3.up * 0.4f, FloatingText.Warning);
        return false;
    }

    protected virtual void Place(FoodItem item, int index)
    {
        items[index] = item;
        item.Holder = this;
        item.transform.SetParent(slots[index], false);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;
    }

    public virtual void Remove(FoodItem item)
    {
        for (int i = 0; i < items.Length; i++)
            if (items[i] == item) items[i] = null;
        item.Holder = null;
        item.HideBar();
        item.transform.SetParent(null, true);
    }

    protected bool HasAnyItem()
    {
        foreach (var i in items) if (i != null) return true;
        return false;
    }

    public virtual string HoverText => displayName;
}
