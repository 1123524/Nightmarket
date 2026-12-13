using System.Collections.Generic;
using UnityEngine;

// 射氣球：6 發飛鏢，點擊牆上的氣球把它射破
public class BalloonGame : MiniGame
{
    public Transform board;           // 氣球牆（氣球排在它前面）
    public Material balloonMaterial;
    public int columns = 6, rows = 3;
    public float spacingX = 0.55f, spacingY = 0.45f;
    public int darts = 6;

    readonly List<Transform> balloons = new List<Transform>();
    readonly List<Vector3> basePositions = new List<Vector3>();
    int shotsLeft, popped;
    float t;

    static readonly Color[] Colors =
    {
        new Color(1f, 0.25f, 0.3f), new Color(1f, 0.85f, 0.2f), new Color(0.3f, 0.7f, 1f),
        new Color(0.4f, 0.9f, 0.4f), new Color(1f, 0.5f, 0.9f), new Color(1f, 0.6f, 0.2f),
    };

    public override string Status => $"飛鏢剩 {shotsLeft} 支　射破 {popped} 顆　（點擊氣球射擊）";

    // 還沒開始玩時，牆上就先掛滿氣球
    void Start()
    {
        SpawnBalloons();
    }

    protected override void OnBegin()
    {
        shotsLeft = darts;
        popped = 0;
        SpawnBalloons();
    }

    void SpawnBalloons()
    {
        foreach (var b in balloons) if (b) Destroy(b.gameObject);
        balloons.Clear();
        basePositions.Clear();

        for (int r = 0; r < rows; r++)
            for (int c = 0; c < columns; c++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                b.name = "Balloon";
                b.transform.SetParent(board, false);
                Vector3 local = new Vector3((c - (columns - 1) / 2f) * spacingX, (r - (rows - 1) / 2f) * spacingY, 0.2f);
                b.transform.localPosition = local;
                b.transform.localScale = new Vector3(0.3f, 0.36f, 0.3f);
                var rend = b.GetComponent<Renderer>();
                rend.sharedMaterial = balloonMaterial;
                rend.material.color = Colors[Random.Range(0, Colors.Length)];
                balloons.Add(b.transform);
                basePositions.Add(local);
            }
    }

    void Update()
    {
        if (!running) return;
        t += Time.deltaTime;

        // 氣球輕輕飄動，增加一點難度
        for (int i = 0; i < balloons.Count; i++)
        {
            if (!balloons[i]) continue;
            Vector3 p = basePositions[i];
            balloons[i].localPosition = p + new Vector3(Mathf.Sin(t * 1.7f + i) * 0.07f, Mathf.Sin(t * 2.3f + i * 0.5f) * 0.05f, 0f);
        }

        HandlePointer();
    }

    protected override void OnClick(Ray ray)
    {
        if (shotsLeft <= 0) return;
        shotsLeft--;
        AudioManager.PlayVaried("whoosh", 0.5f);
        if (Physics.Raycast(ray, out RaycastHit hit, 20f, ~0, QueryTriggerInteraction.Ignore) && hit.transform.name == "Balloon")
        {
            popped++;
            AudioManager.PlayVaried("pop");
            Pop(hit.transform.position, hit.transform.GetComponent<Renderer>().material.color, 0.45f);
            Destroy(hit.transform.gameObject);
        }
        else AudioManager.Play("thud", 0.5f);   // 射到木板
        if (shotsLeft == 0) Invoke(nameof(End), 0.6f);
    }

    void End()
    {
        string prize = popped >= 5 ? "大隻熊熊娃娃" : popped >= 3 ? "小熊鑰匙圈" : "安慰獎：糖果";
        Finish(prize, $"射破了 {popped} 顆氣球！");
    }
}
