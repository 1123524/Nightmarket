using UnityEngine;

// 夜市小遊戲的共同部分：鏡頭移到遊戲視角、XR 射線＋Trigger（模擬器左鍵）遊玩、結束給獎品
public abstract class MiniGame : MonoBehaviour
{
    public string gameName = "小遊戲";
    [TextArea] public string description = "";
    public Transform viewPoint;

    protected bool running;
    public bool IsRunning => running;
    protected Camera cam;

    public abstract string Status { get; }

    public void Begin()
    {
        cam = Camera.main;
        running = true;
        OnBegin();
    }

    protected abstract void OnBegin();

    protected void Finish(string prize, string result)
    {
        running = false;
        AudioManager.StopLoop();
        MarketGame.Instance.EndMiniGame(this, prize, result);
    }

    protected static XRPlayer Player => MarketGame.Instance.player;
    protected Ray PointerRay => Player.PointerRay;

    // 射線點擊（測試時也可以直接呼叫 Click 模擬）
    protected virtual void OnClick(Ray ray) { }

    public void Click(Ray ray)
    {
        if (running) OnClick(ray);
    }

    protected void HandlePointer()
    {
        if (running && Player.TriggerDown) OnClick(PointerRay);
    }

    protected static void Pop(Vector3 pos, Color color, float size)
    {
        var fx = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(fx.GetComponent<Collider>());
        fx.transform.position = pos;
        var r = fx.GetComponent<Renderer>();
        r.sharedMaterial = UnlitMaterial;
        r.material.color = new Color(color.r, color.g, color.b, 0.6f);
        fx.AddComponent<PopFx>().maxSize = size;
    }

    static Material unlit;
    public static Material UnlitMaterial
    {
        get
        {
            if (unlit == null) unlit = new Material(Shader.Find("Sprites/Default"));
            return unlit;
        }
    }
}
