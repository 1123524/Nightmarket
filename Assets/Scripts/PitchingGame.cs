using System.Collections;
using UnityEngine;

// 棒球九宮格：準星先左右、再上下移動，各點一下就把球丟出去，打倒 1～9 號板子
public class PitchingGame : MiniGame
{
    public Transform board;            // 九宮格中心（板子排在它前面）
    public Transform[] panels;         // 9 塊板子（由左上到右下）
    public Transform throwStart;
    public Material ballMaterial;
    public Material markerMaterial;
    public float cell = 0.42f;
    public int balls = 9;

    Transform marker, ball;
    bool[] down;
    int ballsLeft, knocked, stage;   // stage 0 = 左右，1 = 上下，2 = 飛行中
    float sweep, aimX, aimY;

    public override string Status
    {
        get
        {
            string step = stage == 0 ? "點擊決定【左右】" : stage == 1 ? "點擊決定【上下】" : "…";
            return $"球剩 {ballsLeft} 顆　打倒 {knocked} 塊　連線 {Lines()} 條　{step}";
        }
    }

    protected override void OnBegin()
    {
        ballsLeft = balls;
        knocked = 0;
        stage = 0;
        sweep = 0f;
        down = new bool[9];
        foreach (var p in panels) p.localRotation = Quaternion.identity;
        if (marker == null)
        {
            var m = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(m.GetComponent<Collider>());
            m.transform.SetParent(board, false);
            m.transform.localScale = new Vector3(0.12f, 0.005f, 0.12f);
            m.transform.localRotation = Quaternion.Euler(90, 0, 0);
            m.GetComponent<Renderer>().sharedMaterial = markerMaterial;
            marker = m.transform;
        }
        marker.gameObject.SetActive(true);
    }

    void Update()
    {
        if (!running || stage == 2) return;
        sweep += Time.deltaTime * 1.5f;
        float ping = Mathf.PingPong(sweep, 2f) - 1f;
        float half = cell * 1.6f;
        if (stage == 0) aimX = ping * half;
        else aimY = ping * half;
        marker.localPosition = new Vector3(aimX, stage == 0 ? 0f : aimY, 0.08f);
        HandlePointer();
    }

    protected override void OnClick(Ray ray)
    {
        if (stage == 0) { stage = 1; sweep = 0.5f; AudioManager.Play("click"); }
        else if (stage == 1) StartCoroutine(Throw(new Vector3(aimX, aimY, 0.05f)));
    }

    IEnumerator Throw(Vector3 localTarget)
    {
        stage = 2;
        ballsLeft--;
        AudioManager.PlayVaried("whoosh", 0.8f);
        if (ball == null)
        {
            var b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(b.GetComponent<Collider>());
            b.transform.localScale = Vector3.one * 0.09f;
            b.GetComponent<Renderer>().sharedMaterial = ballMaterial;
            ball = b.transform;
        }
        ball.gameObject.SetActive(true);
        Vector3 start = throwStart.position;
        Vector3 end = board.TransformPoint(localTarget);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f)
        {
            ball.position = Vector3.Lerp(start, end, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.25f;
            yield return null;
        }

        // 算打到哪一格
        int col = Mathf.FloorToInt((cell * 1.5f - localTarget.x) / cell);   // 玩家看過去的左邊是 +x
        int row = Mathf.FloorToInt((cell * 1.5f - localTarget.y) / cell);
        bool inside = col >= 0 && col < 3 && row >= 0 && row < 3;
        int idx = row * 3 + col;
        if (inside && !down[idx])
        {
            down[idx] = true;
            knocked++;
            AudioManager.Play("thud", 1f);
            StartCoroutine(FallDown(panels[idx]));
            MarketUI.Instance.Toast($"打中 {idx + 1} 號！", MarketUI.Good);
        }
        else
        {
            AudioManager.Play("thud", 0.4f);
            MarketUI.Instance.Toast(inside ? "這塊已經倒了…" : "打到框了！", MarketUI.Warning);
        }
        ball.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);

        if (ballsLeft <= 0 || knocked == 9)
        {
            marker.gameObject.SetActive(false);
            int lines = Lines();
            string prize = lines >= 3 ? "大獎：棒球手套" : lines >= 1 ? "棒球造型鑰匙圈" : knocked >= 4 ? "汽水一瓶" : "安慰獎：口香糖";
            Finish(prize, $"打倒 {knocked} 塊，連成 {lines} 條線！");
        }
        else
        {
            stage = 0;
            sweep = 0f;
        }
    }

    // 九宮格連線（橫、直、斜）
    int Lines()
    {
        if (down == null) return 0;
        int[,] lines = { { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 }, { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 }, { 0, 4, 8 }, { 2, 4, 6 } };
        int n = 0;
        for (int i = 0; i < 8; i++)
            if (down[lines[i, 0]] && down[lines[i, 1]] && down[lines[i, 2]]) n++;
        return n;
    }

    IEnumerator FallDown(Transform panel)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime * 4f)
        {
            panel.localRotation = Quaternion.Euler(-90f * t, 0, 0);
            yield return null;
        }
        panel.localRotation = Quaternion.Euler(-90f, 0, 0);
    }
}
