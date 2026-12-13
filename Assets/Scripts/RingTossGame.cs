using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 套圈圈：準星先左右移動、再前後移動，各點一下決定位置，把圈圈丟出去套瓶子
public class RingTossGame : MiniGame
{
    public Transform field;            // 瓶子擺放區（中心點，地面高度）
    public Material bottleMaterial;
    public Material capMaterial;
    public Material ringMaterial;
    public Material markerMaterial;
    public int rings = 5;
    public int bottleColumns = 5, bottleRows = 3;
    public float bottleSpacing = 0.38f;
    public float hitRadius = 0.12f;

    readonly List<Transform> bottles = new List<Transform>();
    readonly List<GameObject> spawned = new List<GameObject>();
    Transform marker;
    int ringsLeft, hits;
    int stage;            // 0 = 選左右，1 = 選前後，2 = 圈圈飛行中
    float aimX, aimZ, sweep;
    float halfX, halfZ;

    public override string Status
    {
        get
        {
            string step = stage == 0 ? "點擊決定【左右】" : stage == 1 ? "點擊決定【前後】" : "…";
            return $"圈圈剩 {ringsLeft} 個　套中 {hits} 個　{step}";
        }
    }

    protected override void OnBegin()
    {
        foreach (var g in spawned) if (g) Destroy(g);
        spawned.Clear();
        bottles.Clear();
        ringsLeft = rings;
        hits = 0;
        stage = 0;
        halfX = (bottleColumns - 1) / 2f * bottleSpacing + 0.2f;
        halfZ = (bottleRows - 1) / 2f * bottleSpacing + 0.2f;

        for (int r = 0; r < bottleRows; r++)
            for (int c = 0; c < bottleColumns; c++)
            {
                var b = new GameObject("Bottle");
                b.transform.SetParent(field, false);
                b.transform.localPosition = new Vector3((c - (bottleColumns - 1) / 2f) * bottleSpacing, 0f, (r - (bottleRows - 1) / 2f) * bottleSpacing);
                Part(PrimitiveType.Cylinder, b.transform, new Vector3(0, 0.1f, 0), new Vector3(0.1f, 0.1f, 0.1f), bottleMaterial);
                Part(PrimitiveType.Cylinder, b.transform, new Vector3(0, 0.26f, 0), new Vector3(0.04f, 0.06f, 0.04f), bottleMaterial);
                Part(PrimitiveType.Cylinder, b.transform, new Vector3(0, 0.33f, 0), new Vector3(0.05f, 0.012f, 0.05f), capMaterial);
                bottles.Add(b.transform);
                spawned.Add(b);
            }

        marker = Part(PrimitiveType.Cylinder, field, new Vector3(0, 0.01f, 0), new Vector3(0.2f, 0.004f, 0.2f), markerMaterial).transform;
        spawned.Add(marker.gameObject);
    }

    static GameObject Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    void Update()
    {
        if (!running || stage == 2) return;
        sweep += Time.deltaTime * 1.6f;
        float ping = Mathf.PingPong(sweep, 2f) - 1f;

        if (stage == 0) aimX = ping * halfX;
        else aimZ = ping * halfZ;
        marker.localPosition = new Vector3(aimX, 0.01f, stage == 0 ? 0f : aimZ);

        HandlePointer();
    }

    protected override void OnClick(Ray ray)
    {
        if (stage == 0) { stage = 1; sweep = 0.5f; }
        else if (stage == 1) StartCoroutine(Throw(new Vector3(aimX, 0f, aimZ)));
    }

    IEnumerator Throw(Vector3 localTarget)
    {
        stage = 2;
        ringsLeft--;
        AudioManager.PlayVaried("whoosh", 0.7f);

        var ring = Part(PrimitiveType.Cylinder, field, Vector3.zero, new Vector3(0.18f, 0.008f, 0.18f), ringMaterial).transform;
        spawned.Add(ring.gameObject);
        Vector3 start = field.InverseTransformPoint(cam.transform.position + cam.transform.forward * 0.5f - Vector3.up * 0.3f);

        // 找最近的瓶子
        Transform nearest = null;
        float best = float.MaxValue;
        foreach (var b in bottles)
        {
            float d = Vector2.Distance(new Vector2(b.localPosition.x, b.localPosition.z), new Vector2(localTarget.x, localTarget.z));
            if (d < best) { best = d; nearest = b; }
        }
        bool hit = best <= hitRadius;
        Vector3 end = hit ? new Vector3(nearest.localPosition.x, 0.22f, nearest.localPosition.z) : localTarget + Vector3.up * 0.01f;

        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.7f)
        {
            Vector3 p = Vector3.Lerp(start, end, t);
            p.y += Mathf.Sin(t * Mathf.PI) * 0.6f;
            ring.localPosition = p;
            ring.localRotation = Quaternion.Euler(Mathf.Sin(t * 20f) * 10f, t * 720f, 0f);
            yield return null;
        }
        ring.localPosition = end;
        ring.localRotation = Quaternion.identity;

        AudioManager.Play(hit ? "clink" : "thud", hit ? 1f : 0.5f);
        if (hit)
        {
            hits++;
            Pop(ring.position, new Color(1f, 0.9f, 0.3f), 0.35f);
            MarketUI.Instance.Toast("套中了！", MarketUI.Good);
        }

        yield return new WaitForSeconds(0.4f);
        if (ringsLeft <= 0)
        {
            string prize = hits >= 3 ? "大獎：手持電風扇" : hits >= 2 ? "彈珠汽水" : hits >= 1 ? "彈力球" : "安慰獎：口香糖";
            Finish(prize, $"5 個圈圈套中了 {hits} 個！");
        }
        else
        {
            stage = 0;
            sweep = 0f;
        }
    }
}
