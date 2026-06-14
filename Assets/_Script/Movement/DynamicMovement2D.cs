using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class DynamicMovement2D : TickBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;

    private Vector2 inputDirection;
    private Vector2 currentVelocity;

    protected override void OnEnable()
    {
        base.OnEnable();

        if (!TryGetComponent(out rb))
        {
            enabled = false;
            return;
        }

        ConfigureRigidbody();
    }

    private void ConfigureRigidbody()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;

        rb.linearDamping = 0f;
        rb.angularDamping = 0f;

        rb.freezeRotation = true;

        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        rb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;
    }

    private void Update()
    {
        ReadInput();
    }

    private void ReadInput()
    {
        inputDirection.x = Input.GetAxisRaw("Horizontal");
        inputDirection.y = Input.GetAxisRaw("Vertical");

        inputDirection = inputDirection.normalized;
    }

    public override void OnFixedLogicTick(float fixedDeltaTime)
    {
        currentVelocity = inputDirection * moveSpeed;

        rb.linearVelocity = currentVelocity;
    }

    public override void OnVisualUpdate(float interpolationAlpha)
    {
        // Không cần xử lý gì.
        // Rigidbody2D Dynamic đã được Unity nội suy bằng:
        // rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    protected override void OnDisable()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        base.OnDisable();
    }
}