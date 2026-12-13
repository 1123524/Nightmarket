using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 夾娃娃機：爪子先左右移動、再前後移動，各點一下就會往下夾，有 3 次機會
public class ClawGame : MiniGame
{
    public Transform machine;          // 機台內部空間的中心（底部）
    public Vector3 area = new Vector3(1.1f, 1.2f, 0.7f);   // 內部寬、高、深
    public Material[] prizeMaterials;
    public Material clawMaterial;
    public int tries = 3;
    public int prizeCount = 10;
    public float grabRadius = 0.13f;
    [Range(0f, 1f)] public float holdChance = 0.6f;   // 夾到後沒掉下來的機率

    readonly List<Transform> prizes = new List<Transform>();
    Transform claw;
    Transform[] prongs;
    int triesLeft, caught;
    int stage;          // 0 = 左右，1 = 前後，2 = 夾取中
    float sweep, aimX, aimZ;

    public override string Status
    {
        get
        {
            string step = stage == 0 ? "點擊決定【左右】" : stage == 1 ? "點擊決定【前後】，爪子就會夾下去" : "夾夾夾…";
            return $"剩 {triesLeft} 次　夾到 {caught} 隻　{step}";
        }
    }

    void Start()
    {
        BuildClaw();
        SpawnPrizes();
    }

    protected override void OnBegin()
    {
        triesLeft = tries;
        caught = 0;
        stage = 0;
        sweep = 0f;
        if (prizes.Count < 4) SpawnPrizes();
        AudioManager.StartLoop("claw_motor", 0.5f);
    }

    void BuildClaw()
    {
        claw = new GameObject("Claw").transform;
        claw.SetParent(machine, false);
        claw.localPosition = new Vector3(0, area.y - 0.15f, 0);
        Part(PrimitiveType.Cylinder, claw, new Vector3(0, 0.35f, 0), new Vector3(0.02f, 0.35f, 0.02f));   // 吊繩
        Part(PrimitiveType.Sphere, claw, Vector3.zero, new Vector3(0.12f, 0.08f, 0.12f));
        prongs = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            var pivot = new GameObject("Prong").transform;
            pivot.SetParent(claw, false);
            pivot.localRotation = Quaternion.Euler(0, i * 120f, 0);
            Part(PrimitiveType.Cube, pivot, new Vector3(0, -0.08f, 0.07f), new Vector3(0.02f, 0.16f, 0.02f));
            prongs[i] = pivot;
        }
        SetProngs(1f);
    }

    void Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale)
    {
        var g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = clawMaterial;
    }

    // 1 = 張開，0 = 合起來
    void SetProngs(float open)
    {
        foreach (var p in prongs)
        {
            var e = p.localEulerAngles;
            p.localEulerAngles = new Vector3(Mathf.Lerp(-5f, 30f, open), e.y, 0f);
        }
    }

    void SpawnPrizes()
    {
        foreach (var p in prizes) if (p) Destroy(p.gameObject);
        prizes.Clear();
        for (int i = 0; i < prizeCount; i++)
        {
            // 小熊娃娃：身體＋頭＋兩個耳朵
            var bear = new GameObject("Plush").transform;
            bear.SetParent(machine, false);
            bear.localPosition = new Vector3(Random.Range(-area.x, area.x) * 0.42f, 0.08f, Random.Range(-area.z, area.z) * 0.38f);
            bear.localRotation = Quaternion.Euler(0, Random.Range(0, 360), Random.Range(-15, 15));
            var mat = prizeMaterials[i % prizeMaterials.Length];
            Plush(bear, PrimitiveType.Sphere, new Vector3(0, 0, 0), new Vector3(0.16f, 0.15f, 0.13f), mat);
            Plush(bear, PrimitiveType.Sphere, new Vector3(0, 0.12f, 0), new Vector3(0.12f, 0.11f, 0.11f), mat);
            Plush(bear, PrimitiveType.Sphere, new Vector3(-0.05f, 0.18f, 0), Vector3.one * 0.045f, mat);
            Plush(bear, PrimitiveType.Sphere, new Vector3(0.05f, 0.18f, 0), Vector3.one * 0.045f, mat);
            prizes.Add(bear);
        }
    }

    static void Plush(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    void Update()
    {
        if (!running || stage == 2) return;
        sweep += Time.deltaTime * 1.3f;
        float ping = Mathf.PingPong(sweep, 2f) - 1f;
        if (stage == 0) aimX = ping * area.x * 0.42f;
        else aimZ = ping * area.z * 0.38f;
        claw.localPosition = new Vector3(aimX, area.y - 0.15f, stage == 0 ? 0f : aimZ);
        HandlePointer();
    }

    protected override void OnClick(Ray ray)
    {
        if (stage == 0) { stage = 1; sweep = 0.5f; AudioManager.Play("click"); }
        else if (stage == 1) StartCoroutine(Grab());
    }

    IEnumerator Grab()
    {
        stage = 2;
        triesLeft--;
        AudioManager.StopLoop();
        AudioManager.Play("claw_drop", 0.8f);

        Vector3 top = claw.localPosition;
        Vector3 bottom = new Vector3(top.x, 0.28f, top.z);
        yield return Move(top, bottom, 0.9f);

        // 找最近的娃娃
        Transform target = null;
        float best = float.MaxValue;
        foreach (var p in prizes)
        {
            float d = Vector2.Distance(new Vector2(p.localPosition.x, p.localPosition.z), new Vector2(top.x, top.z));
            if (d < best) { best = d; target = p; }
        }
        for (float t = 0f; t < 1f; t += Time.deltaTime * 4f) { SetProngs(1f - t); yield return null; }
        AudioManager.Play("thud", 0.6f);

        bool grabbed = target != null && best <= grabRadius;
        bool holds = grabbed && Random.value < holdChance;
        if (grabbed)
        {
            target.SetParent(claw, true);
            prizes.Remove(target);
        }

        // 往上拉，沒夾穩的話半路掉下來
        Vector3 mid = Vector3.Lerp(bottom, top, 0.5f);
        yield return Move(bottom, mid, 0.5f);
        if (grabbed && !holds)
        {
            target.SetParent(machine, true);
            StartCoroutine(Fall(target));
            prizes.Add(target);
            MarketUI.Instance.Toast("啊！掉下去了…", MarketUI.Warning);
        }
        yield return Move(mid, top, 0.5f);

        // 移到出口
        Vector3 exit = new Vector3(area.x * 0.42f, top.y, area.z * 0.38f);
        yield return Move(top, exit, 0.6f);
        for (float t = 0f; t < 1f; t += Time.deltaTime * 4f) { SetProngs(t); yield return null; }

        if (grabbed && holds)
        {
            caught++;
            Pop(target.position, new Color(1f, 0.6f, 0.8f), 0.35f);
            Destroy(target.gameObject);
            AudioManager.Play("ding");
            MarketUI.Instance.Toast("夾到了！", MarketUI.Good);
        }
        else if (!grabbed)
        {
            MarketUI.Instance.Toast("沒夾到…", MarketUI.Warning);
        }

        yield return Move(exit, new Vector3(0, top.y, 0), 0.4f);
        if (triesLeft <= 0)
        {
            string prize = caught >= 2 ? $"小熊娃娃 ×{caught}" : caught == 1 ? "小熊娃娃" : "安慰獎：糖果";
            Finish(prize, caught > 0 ? $"夾到了 {caught} 隻娃娃！" : "一隻都沒夾到…");
        }
        else
        {
            stage = 0;
            sweep = 0f;
            AudioManager.StartLoop("claw_motor", 0.5f);
        }
    }

    IEnumerator Move(Vector3 from, Vector3 to, float seconds)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
        {
            claw.localPosition = Vector3.Lerp(from, to, t);
            yield return null;
        }
        claw.localPosition = to;
    }

    IEnumerator Fall(Transform t)
    {
        Vector3 start = t.localPosition;
        Vector3 end = new Vector3(start.x, 0.08f, start.z);
        for (float k = 0f; k < 1f; k += Time.deltaTime * 3f)
        {
            t.localPosition = Vector3.Lerp(start, end, k * k);
            yield return null;
        }
        t.localPosition = end;
        AudioManager.Play("thud", 0.5f);
    }
}
