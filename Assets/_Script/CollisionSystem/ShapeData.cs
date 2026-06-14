using System;
using UnityEngine;

[Flags]
public enum EntityLayer
{
    None    = 0,
    Default = 1 << 0,
    Player  = 1 << 1,
    Enemy   = 1 << 2,
    Wall    = 1 << 3,
    Bullet  = 1 << 4,
    Vfx     = 1 << 5
}

[ExecuteAlways]
public sealed class ShapeData : MonoBehaviour
{
    public enum ShapeType
    {
        Circle,
        ConvexPolygon
    }

    public enum VertexTransformMode
    {
        FullTransform, // position + rotation + scale
        IgnoreScale    // position + rotation, giữ nguyên kích thước local
    }

    [Header("Collision")]
    [SerializeField] private EntityLayer layer = EntityLayer.Default;
    [SerializeField] private ShapeType type = ShapeType.Circle;

    [Header("Circle")]
    [SerializeField, Min(0f)] private float radius = 0.5f;

    [Tooltip("Offset tâm của hình tròn trong local space.")]
    [SerializeField] private Vector2 centerOffset = Vector2.zero;

    [Header("Polygon")]
    [SerializeField] private Vector2[] localVertices = Array.Empty<Vector2>();

    [Header("Transform")]
    [SerializeField] private VertexTransformMode vertexTransformMode = VertexTransformMode.FullTransform;

    [HideInInspector] public int lastCheckedFrame = -1;

    private Vector2[] _cachedWorldVerts;
    private bool _isDirty = true;
    private Transform _cachedTransform;

    private Vector3 _lastPosition;
    private Quaternion _lastRotation;
    private Vector3 _lastLossyScale;

    public EntityLayer Layer => layer;
    public ShapeType Type => type;
    public float Radius => radius;
    public Vector2 CenterOffset => centerOffset;
    public Vector2[] LocalVertices => localVertices;
    public VertexTransformMode TransformMode => vertexTransformMode;

    private void Awake()
    {
        CacheTransform();
        MarkDirty();
    }

    private void OnEnable()
    {
        CacheTransform();
        MarkDirty();
    }

    private void OnValidate()
    {
        CacheTransform();

        if (radius < 0f)
            radius = 0f;

        if (localVertices == null)
            localVertices = Array.Empty<Vector2>();

        MarkDirty();
    }

    public void MarkDirty()
    {
        _isDirty = true;
    }

    public void SetCenterOffset(Vector2 newOffset)
    {
        if (centerOffset == newOffset)
            return;

        centerOffset = newOffset;
        MarkDirty();
    }

    public void SetRadius(float newRadius)
    {
        float clamped = Mathf.Max(0f, newRadius);
        if (Mathf.Approximately(radius, clamped))
            return;

        radius = clamped;
        MarkDirty();
    }

    private void CacheTransform()
    {
        if (_cachedTransform == null)
            _cachedTransform = transform;
    }

    private bool HasTransformChanged()
    {
        if (_cachedTransform == null)
            _cachedTransform = transform;

        if (_isDirty)
            return true;

        if (_cachedTransform.position != _lastPosition)
            return true;

        if (_cachedTransform.rotation != _lastRotation)
            return true;

        if (_cachedTransform.lossyScale != _lastLossyScale)
            return true;

        return false;
    }

    private void UpdateCachedTransformState()
    {
        if (_cachedTransform == null)
            _cachedTransform = transform;

        _lastPosition = _cachedTransform.position;
        _lastRotation = _cachedTransform.rotation;
        _lastLossyScale = _cachedTransform.lossyScale;
    }

    public Vector2 GetWorldCenter()
    {
        CacheTransform();

        if (type != ShapeType.Circle)
            return _cachedTransform.position;

        if (vertexTransformMode == VertexTransformMode.FullTransform)
        {
            Vector3 world = _cachedTransform.TransformPoint(new Vector3(centerOffset.x, centerOffset.y, 0f));
            return new Vector2(world.x, world.y);
        }

        Vector3 rotated = _cachedTransform.rotation * new Vector3(centerOffset.x, centerOffset.y, 0f);
        Vector3 worldPos = _cachedTransform.position + rotated;
        return new Vector2(worldPos.x, worldPos.y);
    }

    public float GetWorldRadius()
    {
        CacheTransform();

        if (vertexTransformMode == VertexTransformMode.IgnoreScale)
            return radius;

        Vector3 s = _cachedTransform != null ? _cachedTransform.lossyScale : transform.lossyScale;
        float scale = Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y));
        return radius * scale;
    }

    public Vector2[] GetWorldVertices()
    {
        if (type != ShapeType.ConvexPolygon)
            return Array.Empty<Vector2>();

        if (localVertices == null || localVertices.Length < 3)
            return Array.Empty<Vector2>();

        CacheTransform();

        if (_cachedWorldVerts == null || _cachedWorldVerts.Length != localVertices.Length)
        {
            _cachedWorldVerts = new Vector2[localVertices.Length];
            _isDirty = true;
        }

        if (HasTransformChanged())
            RebuildWorldVertices();

        return _cachedWorldVerts;
    }

    private void RebuildWorldVertices()
    {
        if (_cachedTransform == null)
            _cachedTransform = transform;

        if (_cachedWorldVerts == null || _cachedWorldVerts.Length != localVertices.Length)
            _cachedWorldVerts = new Vector2[localVertices.Length];

        for (int i = 0; i < localVertices.Length; i++)
            _cachedWorldVerts[i] = TransformLocalPoint(localVertices[i]);

        _isDirty = false;
        UpdateCachedTransformState();
    }

    private Vector2 TransformLocalPoint(Vector2 localPoint)
    {
        if (vertexTransformMode == VertexTransformMode.FullTransform)
        {
            Vector3 world = _cachedTransform.TransformPoint(new Vector3(localPoint.x, localPoint.y, 0f));
            return new Vector2(world.x, world.y);
        }

        Vector3 rotated = _cachedTransform.rotation * new Vector3(localPoint.x, localPoint.y, 0f);
        Vector3 worldPos = _cachedTransform.position + rotated;
        return new Vector2(worldPos.x, worldPos.y);
    }

    private void OnDrawGizmos()
    {
        DrawGizmos(false);
    }

    private void OnDrawGizmosSelected()
    {
        DrawGizmos(true);
    }

    private void DrawGizmos(bool selected)
    {
        CacheTransform();

        if (HasTransformChanged())
        {
            if (type == ShapeType.ConvexPolygon)
                RebuildWorldVertices();
            else
                UpdateCachedTransformState();
        }

        if (type == ShapeType.Circle)
        {
            Gizmos.color = selected ? Color.yellow : new Color(0f, 1f, 0f, 0.5f);

            Vector2 center2 = GetWorldCenter();
            Vector3 center = new Vector3(center2.x, center2.y, _cachedTransform.position.z);
            float worldRadius = GetWorldRadius();

            Gizmos.DrawSphere(center, 0.03f);
            Gizmos.DrawWireSphere(center, worldRadius);
            return;
        }

        if (type == ShapeType.ConvexPolygon)
        {
            Vector2[] worldVerts = GetWorldVertices();
            if (worldVerts == null || worldVerts.Length < 3)
                return;

            Gizmos.color = selected ? Color.yellow : new Color(0f, 1f, 0f, 0.5f);

            int count = worldVerts.Length;
            for (int i = 0; i < count; i++)
            {
                Vector2 current = worldVerts[i];
                Vector2 next = worldVerts[(i + 1) % count];

                Gizmos.DrawLine(current, next);

                if (selected)
                    Gizmos.DrawSphere(current, 0.04f);
            }
        }
    }

    public bool IsValidPolygon()
    {
        return type == ShapeType.ConvexPolygon && localVertices != null && localVertices.Length >= 3;
    }
}