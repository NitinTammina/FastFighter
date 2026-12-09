using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private InputActionAsset PlayerControls;
    [SerializeField] private string actionMap = "Player1";
    [SerializeField] private Transform opponent;

    [Header("Movement")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpCooldown = 0.3f;

    [Header("Punch")]
    [SerializeField] private float punchDamage = 10f;
    [SerializeField] private float punchReach = 0.8f;     // how far in front the hit lands
    [SerializeField] private float punchHeight = 0.3f;    // how high above the center
    [SerializeField] private float punchRadius = 0.35f;
    [SerializeField] private float punchWindup = 0.08f;
    [SerializeField] private float punchRecovery = 0.25f;
    [SerializeField] private float knockbackSpeed = 4f;

    [Header("Crouch")]
    [SerializeField, Range(0.3f, 0.9f)] private float crouchScale = 0.6f;

    private InputAction moveAction, jumpAction, attackAction, crouchAction;
    private Rigidbody2D rb;
    private Collider2D col;
    private CapsuleCollider2D capsule;
    private SpriteJuice juice;

    private Vector2 moveInput;
    private Vector2 standingSize, standingOffset;
    private bool crouching, punching;
    private float lastJump, knockbackTimer;
    private float lastPunch = -99f;
    private int facing = 1;   // 1 = faces right, -1 = faces left

    public bool IsCrouching => crouching;

    void Awake()
    {
        PlayerControls = Instantiate(PlayerControls);
        var map = PlayerControls.FindActionMap(actionMap);
        moveAction = map.FindAction("Move");
        jumpAction = map.FindAction("Jump");
        attackAction = map.FindAction("Attack");
        crouchAction = map.FindAction("Crouch");

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        capsule = GetComponent<CapsuleCollider2D>();
        juice = GetComponent<SpriteJuice>();

        if (capsule != null)
        {
            standingSize = capsule.size;
            standingOffset = capsule.offset;
        }
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        // face the opponent (or the last direction moved if none is set)
        if (opponent != null)
            facing = opponent.position.x > transform.position.x ? 1 : -1;
        else if (Mathf.Abs(moveInput.x) > 0.1f)
            facing = moveInput.x > 0f ? 1 : -1;
        if (juice != null) juice.SetFacing(facing);

        SetCrouch(crouchAction.IsPressed() && !punching && IsGrounded());

        if (attackAction.WasPressedThisFrame())
            TryPunch();
    }

    void FixedUpdate()
    {
        // while being knocked back, let the push play out
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        if (IsGrounded() && !crouching && jumpAction.IsPressed()
            && Time.time - lastJump > jumpCooldown)
        {
            lastJump = Time.time;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        float moveX = crouching ? 0f : moveInput.x * speed;
        rb.linearVelocity = new Vector2(moveX, rb.linearVelocity.y);
    }

    // ---------- Crouch ----------
    private void SetCrouch(bool crouch)
    {
        if (crouch == crouching) return;
        crouching = crouch;

        if (capsule != null)
        {
            float newHeight = crouch ? standingSize.y * crouchScale : standingSize.y;
            capsule.size = new Vector2(standingSize.x, newHeight);
            // keep the feet in place while the top comes down
            capsule.offset = new Vector2(standingOffset.x,
                standingOffset.y - (standingSize.y - newHeight) / 2f);
        }
        if (juice != null) juice.SetCrouching(crouch);
    }

    // ---------- Punch ----------
    private void TryPunch()
    {
        if (crouching || punching) return;
        if (Time.time - lastPunch < punchWindup + punchRecovery) return;
        lastPunch = Time.time;
        StartCoroutine(PunchRoutine());
    }

    private IEnumerator PunchRoutine()
    {
        punching = true;
        if (juice != null) juice.PlayPunch();

        yield return new WaitForSeconds(punchWindup);

        if (!enabled) { punching = false; yield break; }   // defeated mid-punch

        Vector2 point = (Vector2)transform.position
                      + new Vector2(facing * punchReach, punchHeight);

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(point, punchRadius))
        {
            PlayerController other = hit.GetComponentInParent<PlayerController>();
            if (other == null || other == this) continue;

            if (other.IsCrouching)
            {
                Debug.Log(other.name + " ducked " + name + "'s punch");
            }
            else
            {
                Health h = other.GetComponent<Health>();
                if (h != null) h.TakeDamage(punchDamage);
                other.Knockback(new Vector2(facing * knockbackSpeed, 2f));
            }
            break;
        }

        yield return new WaitForSeconds(punchRecovery);
        punching = false;
    }

    public void Knockback(Vector2 velocity)
    {
        knockbackTimer = 0.15f;
        rb.linearVelocity = velocity;
    }

    // ---------- Ground check (ignores this player's own collider) ----------
    private bool IsGrounded()
    {
        Bounds b = col.bounds;
        RaycastHit2D[] hits = Physics2D.RaycastAll(b.center, Vector2.down, b.extents.y + 0.1f);
        foreach (RaycastHit2D h in hits)
        {
            if (h.collider != null && h.collider != col && !h.collider.isTrigger)
                return true;
        }
        return false;
    }

    // Select a player in Play mode / Scene view to see the punch area in yellow
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + new Vector3(facing * punchReach, punchHeight, 0f), punchRadius);
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        attackAction.Enable();
        crouchAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        attackAction.Disable();
        crouchAction.Disable();
    }
}