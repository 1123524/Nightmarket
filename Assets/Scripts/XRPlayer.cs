using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.InputSystem;

// XR 版的玩家：取代原本的 PlayerWalker。
// 移動交給 XRI 的 Locomotion（搖桿）與 XR Device Simulator（WASD 平移頭部）；
// 這裡負責：不讓頭走出夜市、找出射線指到的攤位、商店/小遊戲時把頭固定住、腳步聲。
[RequireComponent(typeof(XROrigin))]
[DefaultExecutionOrder(-100)]   // 要在 ContinuousMoveProvider 讀搖桿之前決定這一幀能不能動
public class XRPlayer : MonoBehaviour
{
    public float interactDistance = 4f;
    public float moveSpeed = 2.4f;   // 使用者覺得 1.4（正常走路）太慢
    public const float WalkSpeed = 2.4f, SprintSpeed = 4f;   // 模擬器 WASD：走路／按住 Shift 加速（m/s）
    public float snapTurnAmount = 45f;

    XROrigin origin;
    Transform head;
    XRRayInteractor[] rays;            // [0] 右手、[1] 左手
    ActionBasedController[] hands;     // 同上
    LocomotionProvider[] providers;
    int activeHand;

    bool locked;                       // 商店、小遊戲、選單時：頭固定在 lockHead
    Vector3 lockHead;
    bool hasReturn;                    // TeleportHeadTo 之前的位置，ResetCamera 用
    Vector3 returnHead;
    float returnYaw;

    Vector3 lastHead;
    float stepDistance;

    public Stall LookedAtStall { get; private set; }
    public bool AtExit => MarketLayout.IsAtExit(HeadPosition);
    public Vector3 HeadPosition => head.position;
    public Quaternion HeadRotation => head.rotation;
    public Camera Camera => origin.Camera;

    public Ray PointerRay
    {
        get
        {
            var ray = rays[activeHand] != null ? rays[activeHand] : rays[0];
            var t = ray != null ? ray.rayOriginTransform : head;
            return new Ray(t.position, t.forward);
        }
    }

    // 模擬器的左鍵 = 目前控制的那隻手按 Trigger
    public bool TriggerDown
    {
        get
        {
            for (int i = 0; i < hands.Length; i++)
                if (Pressed(hands[i], true)) { activeHand = i; return true; }
            return false;
        }
    }

    public bool TriggerHeld
    {
        get
        {
            for (int i = 0; i < hands.Length; i++)
                if (Pressed(hands[i], false)) { activeHand = i; return true; }
            return false;
        }
    }

    static bool Pressed(ActionBasedController c, bool thisFrame)
    {
        var a = c != null ? c.activateAction.action : null;
        if (a == null) return false;
        return thisFrame ? a.WasPressedThisFrame() : a.IsPressed();
    }

    void Awake()
    {
        origin = GetComponent<XROrigin>();
        head = origin.Camera.transform;
        providers = GetComponentsInChildren<LocomotionProvider>(true);

        rays = new XRRayInteractor[2];
        hands = new ActionBasedController[2];
        foreach (var c in GetComponentsInChildren<ActionBasedController>(true))
        {
            int i = c.name.Contains("Left") ? 1 : 0;
            hands[i] = c;
            foreach (var r in c.GetComponentsInChildren<XRRayInteractor>(true))
                if (!r.name.Contains("Teleport")) rays[i] = r;
        }
        foreach (var r in rays)
            if (r != null) r.raycastTriggerInteraction = QueryTriggerInteraction.Collide;   // 攤位的感應區是 trigger

        foreach (var p in providers)
        {
            if (p is ActionBasedContinuousMoveProvider move) move.moveSpeed = moveSpeed;
            if (p is ActionBasedSnapTurnProvider snap) snap.turnAmount = snapTurnAmount;
        }
    }

    void Start()
    {
        lastHead = head.position;
        simulator = FindObjectOfType<XRDeviceSimulator>();
    }

    // 模擬器：Shift/空白鍵 + WASD 是推手把搖桿（比單按 W 快）。先放開 Shift 時模擬器不再更新搖桿，
    // 搖桿會卡在最後的方向，人一直往前衝。所以只有「正在操作手把、而且 WASD 真的按著」才讓搖桿生效。
    // 真的頭盔（沒有模擬器）照常用搖桿。
    public static bool StickMoveAllowed(bool simulator, bool manipulatingController, bool moveKeyHeld) =>
        !simulator || (manipulatingController && moveKeyHeld);

    XRDeviceSimulator simulator;

    // 模擬器 WASD 的速度 = 0.2（預設每軸速度）× 倍率。Shift 已從模擬器的「操作左手把」拿掉，改當加速鍵，
    // 這樣加速時仍是一般走路模式，右鍵＋滑鼠照樣轉頭
    public static float KeyboardMultiplier(bool sprint) => (sprint ? SprintSpeed : WalkSpeed) / 0.2f;

    void Update()
    {
        if (simulator == null && Time.time < 5f) simulator = FindObjectOfType<XRDeviceSimulator>();   // 模擬器可能比 Start 晚生出來
        var kb = Keyboard.current;
        bool keys = kb != null && (kb.wKey.isPressed || kb.aKey.isPressed || kb.sKey.isPressed || kb.dKey.isPressed);
        bool sim = simulator != null && simulator.isActiveAndEnabled;
        bool hand = sim && (simulator.manipulatingLeftController || simulator.manipulatingRightController);
        bool allowed = StickMoveAllowed(sim, hand, keys);
        if (sim)
        {
            simulator.keyboardXTranslateSpeed = simulator.keyboardZTranslateSpeed = 0.2f;
            simulator.keyboardBodyTranslateMultiplier = KeyboardMultiplier(kb != null && kb.leftShiftKey.isPressed);
        }
        foreach (var p in providers)
            if (p is ActionBasedContinuousMoveProvider) p.enabled = !locked && allowed;
    }

    // 開關移動：關掉時把頭固定在目前位置（模擬器的 WASD 會直接移動頭，不經過 Locomotion）
    public bool Locked => locked;

    // 鎖定時：水平拉回 lockHead，高度限制在可走範圍
    public static Vector3 LockCorrection(Vector3 lockHead, Vector3 head)
    {
        var d = lockHead - head;
        d.y = MarketLayout.HeightCorrection(head.y);
        return d;
    }

    public void SetLocomotion(bool on)
    {
        foreach (var p in providers) p.enabled = on;
        if (!on && !locked) lockHead = head.position;
        locked = !on;
        if (locked) LookedAtStall = null;
    }

    // 小遊戲：把頭移到 viewPoint、面向 rot 的水平方向
    public void TeleportHeadTo(Vector3 pos, Quaternion rot)
    {
        if (!hasReturn)
        {
            hasReturn = true;
            returnHead = head.position;
            returnYaw = head.eulerAngles.y;
        }
        MoveHead(pos, rot.eulerAngles.y);
    }

    // 回到 TeleportHeadTo 之前的位置
    public void ResetCamera()
    {
        if (!hasReturn) return;
        hasReturn = false;
        MoveHead(returnHead, returnYaw);
    }

    void MoveHead(Vector3 pos, float yaw)
    {
        origin.RotateAroundCameraUsingOriginUp(Mathf.DeltaAngle(head.eulerAngles.y, yaw));
        origin.MoveCameraToWorldLocation(pos);
        lockHead = pos;
        lastHead = pos;
    }

    void LateUpdate()
    {
        Vector3 h = head.position;
        Vector3 fix;
        if (locked) fix = LockCorrection(lockHead, h);
        else fix = MarketLayout.OriginCorrection(h);
        if (fix != Vector3.zero) transform.position += fix;

        if (locked) { lastHead = head.position; return; }

        Footsteps();
        FindStall();
        if (TriggerDown && !OverUI())
        {
            if (LookedAtStall) LookedAtStall.Interact();
        }
    }

    void Footsteps()
    {
        Vector3 d = head.position - lastHead;
        d.y = 0f;
        lastHead = head.position;
        stepDistance += d.magnitude;
        if (stepDistance > 0.75f)
        {
            stepDistance = 0f;
            AudioManager.PlayVaried("footstep_" + Random.Range(0, 5), 0.45f);
        }
    }

    void FindStall()
    {
        LookedAtStall = null;
        foreach (int i in new[] { activeHand, 1 - activeHand })
        {
            var r = rays[i];
            if (r == null || !r.isActiveAndEnabled) continue;
            if (!r.TryGetCurrent3DRaycastHit(out RaycastHit hit)) continue;
            if (Vector3.Distance(r.rayOriginTransform.position, hit.point) > interactDistance) continue;
            var s = hit.collider.GetComponentInParent<Stall>();
            if (s) { LookedAtStall = s; activeHand = i; return; }
        }
    }

    bool OverUI()
    {
        foreach (var r in rays)
            if (r != null && r.IsOverUIGameObject()) return true;
        return false;
    }
}
