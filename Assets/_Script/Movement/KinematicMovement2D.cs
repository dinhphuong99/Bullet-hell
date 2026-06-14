using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public sealed class KinematicMovement2D : TickBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Collision")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float skinWidth = 0.02f;

    private Rigidbody2D rb;
    private Collider2D col;

    private readonly RaycastHit2D[] castResults = new RaycastHit2D[8];
    private ContactFilter2D contactFilter;

    private Vector2 input;

    private Vector2 simulationPosition;
    private Vector2 previousSimulationPosition;

    protected override void OnEnable()
    {
        base.OnEnable();

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        rb.interpolation = RigidbodyInterpolation2D.None;

        simulationPosition = rb.position;
        previousSimulationPosition = simulationPosition;

        contactFilter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = obstacleMask,
            useTriggers = false
        };
    }

    private void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        input = input.normalized;
    }

    public override void OnFixedLogicTick(float fixedDeltaTime)
    {
        previousSimulationPosition = simulationPosition;

        Vector2 moveDelta =
            input *
            moveSpeed *
            fixedDeltaTime;

        Move(moveDelta);
    }

    private void Move(Vector2 moveDelta)
    {
        float distance = moveDelta.magnitude;

        if (distance <= Mathf.Epsilon)
            return;

        Vector2 direction = moveDelta / distance;

        int hitCount = rb.Cast(
            direction,
            contactFilter,
            castResults,
            distance + skinWidth
        );

        float allowedDistance = distance;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = castResults[i];

            if (hit.distance <= 0f)
                continue;

            float candidateDistance =
                hit.distance - skinWidth;

            if (candidateDistance < allowedDistance)
                allowedDistance = candidateDistance;
        }

        allowedDistance = Mathf.Max(0f, allowedDistance);

        simulationPosition +=
            direction *
            allowedDistance;
    }

    public override void OnVisualUpdate(float interpolationAlpha)
    {
        Vector2 visualPosition =
            Vector2.Lerp(
                previousSimulationPosition,
                simulationPosition,
                interpolationAlpha);

        transform.position = visualPosition;
    }

    private void LateUpdate()
    {
        rb.position = simulationPosition;
    }
}