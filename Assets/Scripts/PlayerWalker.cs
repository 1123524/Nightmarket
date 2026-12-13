using UnityEngine;

// 第一人稱逛街：WASD 走路、Shift 快走、滑鼠看，看著攤位按 E 進去逛
[RequireComponent(typeof(CharacterController))]
public class PlayerWalker : MonoBehaviour
{
    public Transform cameraPivot;
    public float walkSpeed = 3f;
    public float runSpeed = 5.5f;
    public float mouseSensitivity = 2.2f;
    public float interactDistance = 4f;

    CharacterController controller;
    float pitch;
    float verticalVelocity;
    float bobPhase;
    Vector3 cameraRest;
    float stepDistance;

    public Stall LookedAtStall { get; private set; }
    public bool AtExit => MarketLayout.IsAtExit(transform.position);

    public Vector3 HeadPosition => transform.TransformPoint(cameraRest);
    public Quaternion HeadRotation => transform.rotation * Quaternion.Euler(pitch, 0f, 0f);

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        cameraRest = cameraPivot.localPosition;
    }

    void OnDisable()
    {
        LookedAtStall = null;
    }

    public void ResetCamera()
    {
        cameraPivot.localPosition = cameraRest;
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Update()
    {
        // 視角
        transform.Rotate(0f, Input.GetAxis("Mouse X") * mouseSensitivity, 0f);
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, -60f, 70f);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // 移動
        Vector3 input = Vector3.ClampMagnitude(new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")), 1f);
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        Vector3 move = transform.TransformDirection(input) * speed;
        verticalVelocity = controller.isGrounded ? -1f : verticalVelocity + Physics.gravity.y * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // 走路時鏡頭輕微晃動
        if (input.sqrMagnitude > 0.01f)
        {
            bobPhase += Time.deltaTime * speed * 2.2f;
            cameraPivot.localPosition = cameraRest + new Vector3(0f, Mathf.Sin(bobPhase * 2f) * 0.035f, 0f);

            // 腳步聲
            stepDistance += speed * input.magnitude * Time.deltaTime;
            if (stepDistance > 0.75f)
            {
                stepDistance = 0f;
                AudioManager.PlayVaried("footstep_" + Random.Range(0, 5), 0.45f);
            }
        }

        // 限制在兩條街和盡頭廣場裡
        Vector3 p = transform.position;
        Vector3 clamped = MarketLayout.ClampToWalkable(p);
        if (clamped != p)
        {
            controller.enabled = false;
            transform.position = clamped;
            controller.enabled = true;
        }

        // 看著哪個攤位
        LookedAtStall = null;
        var ray = new Ray(cameraPivot.position, cameraPivot.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, ~0, QueryTriggerInteraction.Collide))
            LookedAtStall = hit.collider.GetComponentInParent<Stall>();

        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            if (LookedAtStall) LookedAtStall.Interact();
            else if (AtExit && Input.GetKeyDown(KeyCode.E)) MarketGame.Instance.GoHome("逛完回家囉！");
        }
    }
}
