using UnityEngine;

// 飲料台：放一個杯子，點旁邊的珍珠、紅茶、鮮奶加料
public class DrinkStation : ItemHolder
{
    public FoodItem Cup => items[0];

    public void Dispense(DrinkPart part, Vector3 fxPos)
    {
        if (Cup == null)
        {
            FloatingText.Spawn("先放一個杯子！", fxPos + Vector3.up * 0.3f, FloatingText.Warning);
            return;
        }
        if (!Cup.AddPart(part))
        {
            FloatingText.Spawn("已經加過了", fxPos + Vector3.up * 0.3f, FloatingText.Warning);
            return;
        }
        if (Cup.IsComplete)
            FloatingText.Spawn("珍珠奶茶完成！", Cup.transform.position + Vector3.up * 0.4f, FloatingText.Good);
    }

    public override string HoverText => Cup ? "飲料台：" + Cup.StatusText : "飲料台（把杯子拖過來）";
}
