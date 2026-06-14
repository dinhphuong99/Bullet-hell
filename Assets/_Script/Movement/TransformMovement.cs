    using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ShapeData))]
public sealed class TransformMovement : TickBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)]
    private float moveSpeed = 7f;

    [SerializeField, Min(0f)]
    private float padding = 0.5f;

    [SerializeField]
    private bool allowSliding = true;

    [Tooltip("Số lần resolve va chạm tối đa mỗi tick.")]
    [SerializeField, Min(1)]
    private int resolveIterations = 2;

    [Header("Collision Filtering")]
    [SerializeField]
    private EntityLayer blockingLayers = EntityLayer.Wall;

    [SerializeField]
    private EntityLayer ignoredLayers = EntityLayer.None;

    [Header("Dependencies")]
    [SerializeField]
    private PlayAreaManager playArea;

    [SerializeField]
    private GridManager gridManager;

    private readonly HashSet<GameObject> _nearbyObjects = new();

    private IInputProvider _inputProvider;
    private ShapeData _shapeData;
    private Transform _cachedTransform;

    private Vector2 _previousPosition;
    private Vector2 _currentPosition;

    public Vector2 Velocity { get; private set; }
    public bool IsBlocked { get; private set; }

    private void Awake()
    {
        _cachedTransform = transform;

        _inputProvider = GetComponent<IInputProvider>();
        _shapeData = GetComponent<ShapeData>();

        _currentPosition = _cachedTransform.position;
        _previousPosition = _currentPosition;

        if (_shapeData != null &&
            _shapeData.Type == ShapeData.ShapeType.Circle)
        {
            padding = _shapeData.Radius;
        }
    }

    public override void OnFixedLogicTick(float fixedDeltaTime)
    {
        if (!CanMove())
            return;

        _previousPosition = _currentPosition;

        Vector2 inputDirection =
            _inputProvider.GetMovementDirection();

        if (inputDirection.sqrMagnitude > 1f)
            inputDirection.Normalize();

        Velocity = inputDirection * moveSpeed;

        Move(Velocity * fixedDeltaTime);
    }

    public override void OnVisualUpdate(float interpolationAlpha)
    {
        Vector2 interpolatedPosition = Vector2.Lerp(
            _previousPosition,
            _currentPosition,
            interpolationAlpha);

        _cachedTransform.position = interpolatedPosition;
    }

    private bool CanMove()
    {
        return _inputProvider != null &&
               _shapeData != null &&
               gridManager != null;
    }

    private void Move(Vector2 deltaMovement)
    {
        if (deltaMovement.sqrMagnitude <= Mathf.Epsilon)
            return;

        IsBlocked = false;

        Vector2 nextPosition =
            _currentPosition + deltaMovement;

        int iterations = allowSliding
            ? Mathf.Max(1, resolveIterations)
            : 1;

        for (int iteration = 0; iteration < iterations; iteration++)
        {
            bool resolvedCollision = false;

            GetNearbyObjectsFromGrid(
                nextPosition,
                _nearbyObjects);

            foreach (GameObject obj in _nearbyObjects)
            {
                if (obj == null || !obj.activeInHierarchy)
                    continue;

                ShapeData otherShape =
                    obj.GetComponent<ShapeData>();

                if (otherShape == null ||
                    otherShape == _shapeData)
                {
                    continue;
                }

                if (ShouldIgnore(otherShape.Layer))
                    continue;

                if (!ShouldBlock(otherShape.Layer))
                    continue;

                if (!TryGetCollision(
                        nextPosition,
                        otherShape,
                        out CollisionHit hit))
                {
                    continue;
                }

                IsBlocked = true;

                if (allowSliding)
                {
                    nextPosition += hit.normal * hit.depth;
                    resolvedCollision = true;
                }
                else
                {
                    nextPosition = _currentPosition;
                    break;
                }
            }

            if (IsBlocked && !allowSliding)
                break;

            if (!resolvedCollision)
                break;
        }

        if (playArea != null)
        {
            nextPosition =
                playArea.ClampPosition(
                    nextPosition,
                    padding);
        }

        ApplyPosition(nextPosition);
    }

    private bool ShouldBlock(EntityLayer layer)
    {
        return (blockingLayers & layer) != 0;
    }

    private bool ShouldIgnore(EntityLayer layer)
    {
        return (ignoredLayers & layer) != 0;
    }

    private void ApplyPosition(Vector2 worldPosition)
    {
        _currentPosition = worldPosition;
        _shapeData.MarkDirty();
    }

    private bool TryGetCollision(
        Vector2 predictedPosition,
        ShapeData otherShape,
        out CollisionHit hit)
    {
        hit = default;

        ShapeData.ShapeType myType =
            _shapeData.Type;

        ShapeData.ShapeType otherType =
            otherShape.Type;

        if (myType == ShapeData.ShapeType.Circle)
        {
            return TryCircleCollision(
                predictedPosition,
                otherShape,
                otherType,
                out hit);
        }

        if (myType == ShapeData.ShapeType.ConvexPolygon)
        {
            return TryPolygonCollision(
                predictedPosition,
                otherShape,
                otherType,
                out hit);
        }

        return false;
    }

    private bool TryCircleCollision(
        Vector2 predictedPosition,
        ShapeData otherShape,
        ShapeData.ShapeType otherType,
        out CollisionHit hit)
    {
        hit = default;

        float radius =
            _shapeData.GetWorldRadius();

        if (otherType == ShapeData.ShapeType.Circle)
        {
            return Collision2DUtil.GetCircleVsCircleHit(
                predictedPosition,
                radius,
                otherShape.GetWorldCenter(),
                otherShape.GetWorldRadius(),
                out hit);
        }

        if (otherType == ShapeData.ShapeType.ConvexPolygon)
        {
            return Collision2DUtil.GetCircleVsPolygonHit(
                predictedPosition,
                radius,
                otherShape.GetWorldVertices(),
                out hit);
        }

        return false;
    }

    private bool TryPolygonCollision(
        Vector2 predictedPosition,
        ShapeData otherShape,
        ShapeData.ShapeType otherType,
        out CollisionHit hit)
    {
        hit = default;

        Vector2[] myPredictedVerts =
            GetPredictedVertices(predictedPosition);

        if (myPredictedVerts == null ||
            myPredictedVerts.Length < 3)
        {
            return false;
        }

        if (otherType == ShapeData.ShapeType.ConvexPolygon)
        {
            return Collision2DUtil.GetPolygonVsPolygonHit(
                myPredictedVerts,
                otherShape.GetWorldVertices(),
                out hit);
        }

        if (otherType == ShapeData.ShapeType.Circle)
        {
            bool collided =
                Collision2DUtil.GetCircleVsPolygonHit(
                    otherShape.GetWorldCenter(),
                    otherShape.GetWorldRadius(),
                    myPredictedVerts,
                    out hit);

            if (collided)
            {
                hit.normal = -hit.normal;
            }

            return collided;
        }

        return false;
    }

    private Vector2[] GetPredictedVertices(
        Vector2 predictedPosition)
    {
        Vector2[] currentVerts =
            _shapeData.GetWorldVertices();

        if (currentVerts == null ||
            currentVerts.Length == 0)
        {
            return null;
        }

        Vector2[] predictedVerts =
            new Vector2[currentVerts.Length];

        Vector2 offset =
            predictedPosition - _currentPosition;

        for (int i = 0; i < currentVerts.Length; i++)
        {
            predictedVerts[i] =
                currentVerts[i] + offset;
        }

        return predictedVerts;
    }

    private void GetNearbyObjectsFromGrid(
        Vector2 checkPosition,
        HashSet<GameObject> results)
    {
        results.Clear();

        GridPosition centerGrid =
            gridManager.WorldToGrid(checkPosition);

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                GridPosition checkGrid =
                    new GridPosition(
                        centerGrid.x + x,
                        centerGrid.y + y);

                Cell cell =
                    gridManager.GetCell(checkGrid);

                if (cell == null || cell.IsEmpty)
                    continue;

                foreach (GameObject occupant in cell.Occupants)
                {
                    if (occupant == null)
                        continue;

                    if (occupant == gameObject)
                        continue;

                    results.Add(occupant);
                }
            }
        }
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = Mathf.Max(0f, speed);
    }

    public void SetBlockingLayers(EntityLayer layers)
    {
        blockingLayers = layers;
    }

    public void AddBlockingLayer(EntityLayer layer)
    {
        blockingLayers |= layer;
    }

    public void RemoveBlockingLayer(EntityLayer layer)
    {
        blockingLayers &= ~layer;
    }

    public bool HasBlockingLayer(EntityLayer layer)
    {
        return (blockingLayers & layer) != 0;
    }
}