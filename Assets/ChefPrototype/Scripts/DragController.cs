using UnityEngine;

// 滑鼠操作：點擊拿取、拖曳食物、放開放到工作台或交給客人
public class DragController : MonoBehaviour
{
    public float holdHeight = 1.2f;
    const int IgnoreRaycastLayer = 2;

    Camera cam;
    FoodItem held;
    ItemHolder origin;

    public FoodItem Held => held;
    public string HoverText { get; private set; } = "";

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        HoverText = "";
        if (!NMGame.Instance.IsPlaying)
        {
            if (held) ReturnHeld();
            return;
        }

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, 50f, ~(1 << IgnoreRaycastLayer));

        if (held == null)
        {
            if (hasHit) HoverText = DescribeHover(hit);

            if (Input.GetMouseButtonDown(0) && hasHit && Time.frameCount != NMGame.Instance.StartFrame)
            {
                var item = hit.collider.GetComponentInParent<FoodItem>();
                if (item != null)
                {
                    BeginDrag(item, item.Holder);
                }
                else
                {
                    var click = hit.collider.GetComponentInParent<IClickable>();
                    click?.OnClick(this, HoldPoint(ray));
                }
            }
            return;
        }

        // 拖曳中：食物跟著滑鼠移動
        held.transform.position = Vector3.Lerp(held.transform.position, HoldPoint(ray), 25f * Time.deltaTime);

        IDropTarget target = hasHit ? hit.collider.GetComponentInParent<IDropTarget>() : null;
        HoverText = held.StatusText + (target is IHoverInfo info ? "  →  " + info.HoverText : "");

        if (Input.GetMouseButtonUp(0))
        {
            var item = held;
            held = null;
            item.SetLayerRecursive(0);
            if (target == null || !target.TryDrop(item))
            {
                held = item;
                ReturnHeld();
            }
            origin = null;
        }
    }

    public void BeginDrag(FoodItem item, ItemHolder from)
    {
        held = item;
        origin = from;
        if (from) from.Remove(item);
        item.SetLayerRecursive(IgnoreRaycastLayer);
    }

    // 放不下去時回到原本的位置（新拿的食材就放回食材區）
    void ReturnHeld()
    {
        var item = held;
        held = null;
        item.SetLayerRecursive(0);
        if (origin == null || !origin.TryDrop(item)) Destroy(item.gameObject);
        origin = null;
    }

    Vector3 HoldPoint(Ray ray)
    {
        if (Mathf.Abs(ray.direction.y) < 0.001f) return ray.GetPoint(2f);
        float t = (holdHeight - ray.origin.y) / ray.direction.y;
        if (t < 0f) t = 2f;
        return ray.GetPoint(Mathf.Min(t, 6f));
    }

    static string DescribeHover(RaycastHit hit)
    {
        var item = hit.collider.GetComponentInParent<FoodItem>();
        if (item) return item.StatusText + "（按住拖曳）";
        var info = hit.collider.GetComponentInParent<IHoverInfo>();
        return info != null ? info.HoverText : "";
    }
}
