using System.Collections.Generic;
using UnityEngine;

// 射擊打靶：小鴨子在軌道上來回移動，點擊射擊，打倒越多獎品越好
public class ShootingGame : MiniGame
{
    public Transform rail;             // 靶場中心（鴨子在 rail 的 xy 平面上移動）
    public Material duckMaterial;
    public Material beakMaterial;
    public int bullets = 8;
    public float width = 3.2f;

    class Duck
    {
        public Transform t;
        public float x, y, speed;
        public bool down;
    }

    readonly List<Duck> ducks = new List<Duck>();
    int bulletsLeft, hits;

    public override string Status => $"子彈剩 {bulletsLeft} 發　打倒 {hits} 隻鴨子　（點擊射擊）";

    void Start()
    {
        SpawnDucks();
    }

    protected override void OnBegin()
    {
        bulletsLeft = bullets;
        hits = 0;
        SpawnDucks();
    }

    void SpawnDucks()
    {
        foreach (var d in ducks) if (d.t) Destroy(d.t.gameObject);
        ducks.Clear();
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < 5; i++)
            {
                var duck = new GameObject("Duck").transform;
                duck.SetParent(rail, false);
                Part(duck, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.22f, 0.16f, 0.14f), duckMaterial);
                Part(duck, PrimitiveType.Sphere, new Vector3(0.07f, 0.11f, 0), Vector3.one * 0.11f, duckMaterial);
                Part(duck, PrimitiveType.Sphere, new Vector3(0.13f, 0.1f, 0), new Vector3(0.06f, 0.025f, 0.05f), beakMaterial);
                Part(duck, PrimitiveType.Cube, new Vector3(-0.1f, 0.05f, 0), new Vector3(0.06f, 0.06f, 0.05f), duckMaterial, new Vector3(0, 0, 30));
                var col = duck.gameObject.AddComponent<BoxCollider>();
                col.size = new Vector3(0.3f, 0.3f, 0.15f);
                col.center = new Vector3(0, 0.05f, 0);
                float dir = row == 0 ? 1f : -1f;
                var d = new Duck { t = duck, x = -width / 2f + i * width / 5f, y = row * 0.45f - 0.22f, speed = 0.45f * dir };
                if (dir < 0) duck.localRotation = Quaternion.Euler(0, 180, 0);
                ducks.Add(d);
            }
    }

    static void Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Vector3? euler = null)
    {
        var g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        if (euler.HasValue) g.transform.localEulerAngles = euler.Value;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    void Update()
    {
        // 鴨子一直在軌道上移動，走到盡頭從另一邊出來
        foreach (var d in ducks)
        {
            if (d.down) continue;
            d.x += d.speed * Time.deltaTime;
            if (d.x > width / 2f) d.x -= width;
            if (d.x < -width / 2f) d.x += width;
            d.t.localPosition = new Vector3(d.x, d.y, 0f);
        }
        HandlePointer();
    }

    protected override void OnClick(Ray ray)
    {
        if (bulletsLeft <= 0) return;
        bulletsLeft--;
        AudioManager.PlayVaried("pop", 0.7f);
        if (Physics.Raycast(ray, out RaycastHit hit, 20f, ~0, QueryTriggerInteraction.Ignore))
        {
            var d = ducks.Find(x => x.t == hit.transform);
            if (d != null && !d.down)
            {
                d.down = true;
                hits++;
                d.t.localRotation *= Quaternion.Euler(-80, 0, 0);   // 被打倒
                AudioManager.Play("clink");
            }
        }
        if (bulletsLeft == 0) Invoke(nameof(End), 0.7f);
    }

    void End()
    {
        string prize = hits >= 6 ? "大獎：大黃鴨玩偶" : hits >= 4 ? "小鴨鑰匙圈" : hits >= 2 ? "泡泡水" : "安慰獎：糖果";
        Finish(prize, $"8 發子彈打倒 {hits} 隻鴨子！");
    }
}
