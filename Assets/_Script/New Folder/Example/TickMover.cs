using UnityEngine;

public sealed class TickMover : TickBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 1f;

    private Vector2 _simulationPos;
    private Vector2 _velocity;

    private void Awake()
    {
        _simulationPos = transform.position;
        _velocity = Vector2.right * speed;
    }

    public override void OnFixedLogicTick(float fixedDeltaTime)
    {
        _simulationPos += _velocity * fixedDeltaTime;
    }

    public override void OnVisualUpdate(float interpolationAlpha)
    {
        float extrapolatedTime =
            interpolationAlpha * CustomTime.fixedDeltaTimeFloat;

        Vector2 renderPos =
            _simulationPos + _velocity * extrapolatedTime;

        transform.position = renderPos;
    }
}