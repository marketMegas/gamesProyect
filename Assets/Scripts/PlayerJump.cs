using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerJump : MonoBehaviour
{
    [Header("Salto")]
    [SerializeField] private float jumpForce = 8f;

    [Header("Deteccion de suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.12f;
    [SerializeField] private LayerMask groundLayer = ~0;

    private Rigidbody2D rb;
    private Collider2D col;

    public bool IsGrounded { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        IsGrounded = CheckGround();

        if (IsGrounded && JumpPressed())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private static bool JumpPressed()
    {
        bool keyboard = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool gamepad = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
        return keyboard || gamepad;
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
