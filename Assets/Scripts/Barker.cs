using UnityEngine;

// 老闆叫賣：玩家走近時，頭上冒出字幕泡泡並揮手（同時最多 2 個泡泡）
public class Barker : MonoBehaviour
{
    public const float Range = 5f;
    public const int MaxActive = 2;
    public const float ShowSeconds = 3f;

    public string[] lines;
    public Font font;

    static int active;
    public static int Active => active;
    public bool Showing => bubble != null && bubble.activeSelf;
    public Vector3 BubblePosition => bubble.transform.position;
    float sinceLast;
    float cooldown;
    GameObject bubble;
    TextMesh text;
    float hideAt;
    Animator animator;

    public static bool ShouldBark(float distance, float sinceLast, float cooldown, int activeCount) =>
        distance <= Range && sinceLast >= cooldown && activeCount < MaxActive;

    void Start()
    {
        animator = GetComponent<Animator>();
        cooldown = Random.Range(2f, 8f);   // 第一次叫賣錯開
        BuildBubble();
    }

    void BuildBubble()
    {
        bubble = new GameObject("BarkBubble");
        bubble.transform.SetParent(transform, false);
        bubble.transform.localPosition = new Vector3(0f, 2.1f, 0f);
        var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(bg.GetComponent<Collider>());
        bg.transform.SetParent(bubble.transform, false);
        bg.transform.localPosition = new Vector3(0, 0, 0.01f);
        bg.transform.localScale = new Vector3(1.6f, 0.32f, 1f);
        var mat = new Material(Shader.Find("Unlit/Color")) { color = Color.white };
        bg.GetComponent<Renderer>().sharedMaterial = mat;
        var tgo = new GameObject("Text");
        tgo.transform.SetParent(bubble.transform, false);
        text = tgo.AddComponent<TextMesh>();
        text.font = font;
        text.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        text.fontSize = 64;
        text.characterSize = 0.022f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = Color.black;
        bubble.SetActive(false);
    }

    void Update()
    {
        var game = MarketGame.Instance;
        if (bubble.activeSelf)
        {
            Vector3 cam = game.player.HeadPosition;
            Vector3 dir = bubble.transform.position - cam; dir.y = 0f;   // 永遠面向玩家
            if (dir.sqrMagnitude > 0.001f) bubble.transform.rotation = Quaternion.LookRotation(dir);
            if (Time.time >= hideAt) Hide();
            return;
        }
        sinceLast += Time.deltaTime;
        if (game.Phase != MarketPhase.Walking || lines == null || lines.Length == 0) return;
        float d = Vector3.Distance(transform.position, game.player.HeadPosition);
        if (ShouldBark(d, sinceLast, cooldown, active)) Bark();
    }

    public void Bark()
    {
        text.text = lines[Random.Range(0, lines.Length)];
        // 依字數調整白底寬度
        var bg = bubble.transform.GetChild(0);
        bg.localScale = new Vector3(0.2f + text.text.Length * 0.14f, 0.32f, 1f);
        bubble.SetActive(true);
        hideAt = Time.time + ShowSeconds;
        active++;
        sinceLast = 0f;
        cooldown = Random.Range(8f, 14f);
        if (animator) animator.SetTrigger("Greet");
    }

    void Hide()
    {
        bubble.SetActive(false);
        active = Mathf.Max(0, active - 1);
    }

    void OnDisable()
    {
        if (bubble != null && bubble.activeSelf) Hide();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { active = 0; }
}
