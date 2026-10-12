using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class JumpAndReturn : MonoBehaviour
{
    [Header("Salto")]
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float jumpDuration = 0.6f;
    [SerializeField] private Key jumpKey = Key.Space;

    private Vector3 groundPosition;
    private bool isJumping;

    public bool IsJumping => isJumping;

    private void Awake()
    {
        groundPosition = transform.position;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private void Update()
    {
        if (isJumping || Keyboard.current == null)
            return;

        if (Keyboard.current[jumpKey].wasPressedThisFrame)
            StartCoroutine(JumpRoutine());
    }

    public void SetGround(Vector3 worldPosition)
    {
        groundPosition = worldPosition;
        if (!isJumping)
            transform.position = groundPosition;
    }

    private IEnumerator JumpRoutine()
    {
        isJumping = true;

        float elapsed = 0f;
        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / jumpDuration);
            float offset = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            transform.position = groundPosition + Vector3.up * offset;
            yield return null;
        }

        transform.position = groundPosition;
        isJumping = false;
    }
}
