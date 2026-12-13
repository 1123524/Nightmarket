using UnityEngine;

// 逛夜市的人潮：從入口、出口、盡頭廣場三個地方湧進來，沿著兩條街走，再從某個出口離開
public class MarketCrowd : MonoBehaviour
{
    public GameObject[] characterModels;
    public RuntimeAnimatorController controller;
    public float characterScale = 0.62f;
    public int count = 40;

    Vector3[][] routes;

    void Start()
    {
        float plazaMid = MarketLayout.PlazaStartZ + MarketLayout.PlazaDepth / 2f;
        var front = new Vector3(0, 0, MarketLayout.EntranceZ - 5f);   // 入口廣場外
        var frontMid = new Vector3(0, 0, -6f);                        // 入口廣場中間
        var aIn = new Vector3(MarketLayout.StreetAX, 0, -4f);
        var bOut = new Vector3(MarketLayout.StreetBX, 0, -4f);
        var aTop = new Vector3(MarketLayout.StreetAX, 0, plazaMid);
        var bTop = new Vector3(MarketLayout.StreetBX, 0, plazaMid);
        var mid = new Vector3(0, 0, plazaMid);
        var gate = new Vector3(0, 0, MarketLayout.PlazaEndZ + 6f);

        routes = new[]
        {
            new[] { front, frontMid, aIn, aTop, bTop, bOut, frontMid, front },   // 入口 → 美食街 → 廣場 → 老街 → 回入口
            new[] { front, frontMid, aIn, aTop, mid, gate },                      // 入口 → 美食街 → 從盡頭廣場離開
            new[] { gate, mid, bTop, bOut, frontMid, front },                     // 從盡頭廣場進來 → 老街 → 從入口離開
            new[] { gate, mid, aTop, aIn, frontMid, front },                      // 從盡頭廣場進來 → 美食街
            new[] { front, frontMid, bOut, bTop, aTop, aIn, frontMid, front },    // 反方向逛一圈
            new[] { front, frontMid, aIn, frontMid, bOut, bTop, mid, gate },      // 在入口廣場晃一下再逛老街
        };

        for (int i = 0; i < count; i++) Spawn(true);
    }

    void Spawn(bool anywhere)
    {
        var go = Instantiate(characterModels[Random.Range(0, characterModels.Length)]);
        go.transform.localScale = Vector3.one * characterScale * Random.Range(0.92f, 1.08f);
        var animator = go.GetComponent<Animator>();
        if (animator == null) animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.SetBool("Walking", true);

        var w = go.AddComponent<CrowdWalker>();
        w.crowd = this;
        w.route = routes[Random.Range(0, routes.Length)];
        w.speed = Random.Range(0.8f, 1.3f);
        w.offset = Random.Range(0.4f, 2.1f);   // 靠右走，比較不會迎面撞上
        animator.speed = w.speed / 1.1f;
        w.Place(anywhere ? Random.Range(0, w.route.Length - 1) : 0, anywhere ? Random.value : 0f);
    }

    public void Respawn(CrowdWalker w)
    {
        Destroy(w.gameObject);
        Spawn(false);
    }
}
