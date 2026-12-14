using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    public Transform cam;
    public float walkSpeed = 5f, sprintSpeed = 9f, jumpHeight = 1f, gravity = 20f;
    public float lookSensitivity = 0.1f, flipSeconds = 0.35f;
    public float respawnBelow = -30f, respawnAbove = 60f, pushSpeed = 2.5f;
    public float airAccel = 4f, maxImpactSpeed = 18.5f, reach = 3f;
    public bool canFlip;
    public int flipsPerLanding = 2;

    CharacterController cc;
    InputAction move, look, jump, sprint, flip, interact;
    PressButton aimed;
    float yaw, pitch, roll, vertical, up = 1f;
    int flipsLeft;
    bool grounded;
    Vector3 spawnPos, defaultGravity, horizontal;
    float spawnYaw;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        var actions = InputSystem.actions;
        move = actions.FindAction("Player/Move", true);
        look = actions.FindAction("Player/Look", true);
        jump = actions.FindAction("Player/Jump", true);
        sprint = actions.FindAction("Player/Sprint", true);
        flip = actions.FindAction("Player/Attack", true);
        interact = actions.FindAction("Player/Interact", true);
        spawnPos = transform.position;
        spawnYaw = yaw = transform.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        defaultGravity = Physics.gravity;
        ResetGravity();
    }

    void OnDestroy() => Physics.gravity = defaultGravity;

    public void ResetGravity()
    {
        Physics.gravity = Vector3.down * gravity * up;
        foreach (var rb in FindObjectsByType<Rigidbody>()) rb.WakeUp();
    }

    public void SetCheckpoint(Transform point)
    {
        spawnPos = point.position;
        spawnYaw = point.eulerAngles.y;
    }

    public bool TryFlip()
    {
        if (!canFlip || flipsLeft <= 0) return false;
        flipsLeft--;
        up = -up;
        grounded = false;
        ResetGravity();
        return true;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        var rb = hit.rigidbody;
        if (rb == null || rb.isKinematic || Mathf.Abs(hit.normal.y) > 0.7f) return;
        var push = Vector3.ProjectOnPlane(hit.moveDirection, Vector3.up).normalized * pushSpeed;
        rb.linearVelocity = new Vector3(push.x, rb.linearVelocity.y, push.z);
    }

    void Update()
    {
        var l = look.ReadValue<Vector2>() * lookSensitivity;
        yaw += l.x * up;
        pitch = Mathf.Clamp(pitch - l.y, -85f, 85f);

        if (flip.WasPressedThisFrame()) TryFlip();
        roll = Mathf.MoveTowards(roll, up > 0 ? 0f : 180f, 180f / flipSeconds * Time.deltaTime);

        var facing = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        transform.rotation = Quaternion.AngleAxis(roll, facing) * Quaternion.LookRotation(facing, Vector3.up);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        aimed = Physics.Raycast(cam.position, cam.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore)
            ? hit.collider.GetComponent<PressButton>() : null;
        if (aimed != null && interact.WasPressedThisFrame()) aimed.Press();

        var m = move.ReadValue<Vector2>();
        var dir = Vector3.ProjectOnPlane(transform.right * m.x + transform.forward * m.y, Vector3.up);
        var target = Vector3.ClampMagnitude(dir, 1f) * (sprint.IsPressed() ? sprintSpeed : walkSpeed);
        horizontal = grounded ? target : Vector3.MoveTowards(horizontal, target, airAccel * Time.deltaTime);

        if (grounded && jump.WasPressedThisFrame())
            vertical = Mathf.Sqrt(2f * gravity * jumpHeight) * up;
        else if (grounded)
            vertical = -2f * up;
        else
            vertical -= gravity * up * Time.deltaTime;

        var impact = Mathf.Abs(vertical);
        var flags = cc.Move((horizontal + Vector3.up * vertical) * Time.deltaTime);
        var feet = up > 0 ? CollisionFlags.Below : CollisionFlags.Above;
        var head = up > 0 ? CollisionFlags.Above : CollisionFlags.Below;
        grounded = (flags & feet) != 0 && vertical * up <= 0f;
        var bonk = (flags & head) != 0;
        if ((grounded || bonk) && impact > maxImpactSpeed)
        {
            Respawn();
            return;
        }
        if (grounded) flipsLeft = flipsPerLanding;
        if (bonk && vertical * up > 0f) vertical = 0f;

        if (transform.position.y < respawnBelow || transform.position.y > respawnAbove) Respawn();
    }

    void OnGUI()
    {
        var c = new Vector2(Screen.width, Screen.height) / 2f;
        GUI.Label(new Rect(c.x - 4f, c.y - 10f, 20f, 20f), "+");
        if (aimed != null && !aimed.Pressed) GUI.Label(new Rect(c.x + 16f, c.y - 10f, 200f, 20f), "[E] Press");
    }

    void Respawn()
    {
        cc.enabled = false;
        transform.position = spawnPos;
        cc.enabled = true;
        yaw = spawnYaw;
        pitch = roll = vertical = 0f;
        horizontal = Vector3.zero;
        up = 1f;
        ResetGravity();
    }
}
