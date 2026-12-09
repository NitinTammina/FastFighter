using UnityEngine;

public class SpriteJuice : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private bool artFacesLeft = true;   // your Jane art faces left
    [SerializeField] private float lungeDistance = 0.3f;
    [SerializeField, Range(0.3f, 0.9f)] private float crouchHeight = 0.6f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector3 baseScale, basePos;
    private float baseHeight;
    private float punchTimer, flashTimer;
    private bool crouching, defeated;
    private int facing = 1;
    private const float PunchTime = 0.15f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = visual.GetComponent<SpriteRenderer>();
        baseScale = visual.localScale;
        basePos = visual.localPosition;
        baseHeight = sr.sprite.bounds.size.y * baseScale.y;
    }

    public void PlayPunch() { punchTimer = PunchTime; }
    public void SetCrouching(bool value) { crouching = value; }
    public void Flash() { flashTimer = 0.12f; }

    public void SetFacing(int f)
    {
        facing = f;
        sr.flipX = artFacesLeft ? f > 0 : f < 0;
    }

    public void SetDefeated()
    {
        defeated = true;
        sr.color = Color.white;
        visual.localScale = baseScale;
        visual.localRotation = Quaternion.Euler(0f, 0f, 90f * facing);   // fall backward
        visual.localPosition = basePos + new Vector3(0f, -baseHeight * 0.3f, 0f);
    }

    void Update()
    {
        // hit flash
        flashTimer -= Time.deltaTime;
        sr.color = flashTimer > 0f ? new Color(1f, 0.4f, 0.4f) : Color.white;

        if (defeated) return;

        // walking bob
        float speed = Mathf.Abs(rb.linearVelocity.x);
        float yOffset = (speed > 0.1f && !crouching)
            ? Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.08f : 0f;

        // stretch when jumping up, squash when falling
        float stretch = Mathf.Clamp(rb.linearVelocity.y * 0.03f, -0.15f, 0.15f);
        float x = baseScale.x * (1f - stretch);
        float y = baseScale.y * (1f + stretch);

        // crouch: squash down and keep the feet on the floor
        if (crouching)
        {
            y *= crouchHeight;
            yOffset -= baseHeight * (1f - crouchHeight) / 2f;
        }

        // punch: lunge forward and pop wider
        float xOffset = 0f;
        if (punchTimer > 0f)
        {
            punchTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(punchTimer / PunchTime);
            xOffset = facing * Mathf.Sin(t * Mathf.PI) * lungeDistance;
            x *= 1.2f;
        }

        visual.localPosition = basePos + new Vector3(xOffset, yOffset, 0f);
        visual.localScale = new Vector3(x, y, 1f);
    }
}
