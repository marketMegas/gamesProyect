using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Salto")]
    [SerializeField] private float jumpForce = 9f;
    [SerializeField] private int maxJumps = 3;

    [Header("Deteccion de suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.12f;
    [SerializeField] private LayerMask groundLayer = ~0;

    [Header("Visual")]
    [SerializeField] private Transform spriteRoot;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Animacion")]
    [SerializeField] private Sprite[] moveFrames;
    [SerializeField] private float frameRate = 10f;

    private Rigidbody2D rb;
    private Collider2D col;
    private Vector2 moveInput;
    private bool jumpRequested;
    private int jumpsRemaining;
    private Sprite idleSprite;
    private float frameTimer;
    private int frameIndex;

    public bool IsGrounded { get; private set; }
    public bool IsMoving => Mathf.Abs(moveInput.x) > 0.01f;
    public float MoveSpeed => moveSpeed;
    public int JumpsRemaining => jumpsRemaining;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        jumpsRemaining = maxJumps;

        if (spriteRoot == null)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
                spriteRoot = sr.transform;
        }

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            idleSprite = spriteRenderer.sprite;
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed)
            jumpRequested = true;
    }

    private void Update()
    {
        IsGrounded = CheckGround();

        if (IsGrounded && rb.linearVelocity.y <= 0.01f)
            jumpsRemaining = maxJumps;

        FlipSprite();
        Animate();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

        if (jumpRequested && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpsRemaining--;
        }

        jumpRequested = false;
    }

    private void FlipSprite()
    {
        if (spriteRoot == null || Mathf.Abs(moveInput.x) < 0.01f)
            return;

        Vector3 scale = spriteRoot.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveInput.x);
        spriteRoot.localScale = scale;
    }

    private void Animate()
    {
        if (spriteRenderer == null)
            return;

        if (IsMoving && moveFrames != null && moveFrames.Length > 0)
        {
            float frameDuration = 1f / Mathf.Max(1f, frameRate);
            frameTimer += Time.deltaTime;

            while (frameTimer >= frameDuration)
            {
                frameTimer -= frameDuration;
                frameIndex = (frameIndex + 1) % moveFrames.Length;
            }

            spriteRenderer.sprite = moveFrames[frameIndex];
        }
        else
        {
            frameTimer = 0f;
            frameIndex = 0;
            if (idleSprite != null)
                spriteRenderer.sprite = idleSprite;
        }
    }

    private bool CheckGround()
    {
        Vector2 origin = groundCheck != null ? groundCheck.position : GetFeet();
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, groundCheckRadius, groundLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit.attachedRigidbody == rb || hit.isTrigger)
                continue;
            return true;
        }

        return false;
    }

    private Vector2 GetFeet()
    {
        if (col != null)
            return new Vector2(col.bounds.center.x, col.bounds.min.y + 0.02f);

        return (Vector2)transform.position + Vector2.down * 0.5f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector2 origin = groundCheck != null ? groundCheck.position : GetFeet();
        Gizmos.DrawWireSphere(origin, groundCheckRadius);
    }
}
