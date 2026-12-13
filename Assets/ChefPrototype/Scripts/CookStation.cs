using UnityEngine;

// 油鍋、烤架：放上去就開始煮
public class CookStation : ItemHolder
{
    public ParticleSystem[] effects;    // 冒泡、冒煙

    void Update()
    {
        foreach (var item in items)
            if (item != null) item.AddCook(Time.deltaTime);

        bool active = HasAnyItem();
        foreach (var fx in effects)
        {
            if (fx == null) continue;
            var em = fx.emission;
            em.enabled = active;
        }
    }

    public override string HoverText
    {
        get
        {
            foreach (var i in items)
                if (i != null && i.State == CookState.Cooked) return displayName + "：有東西熟了，快拿起來！";
            return displayName;
        }
    }
}
