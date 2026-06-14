using System;
using UnityEngine;

[ExecuteAlways]
public sealed class EdgeColliderData : MonoBehaviour
{
    public enum VertexTransformMode
    {
        FullTransform,
        IgnoreScale
    }

    [Header("Collision")]
    [SerializeField] private EntityLayer layer = EntityLayer.Default;
    
    [Header("Edge Settings")]
    [SerializeField, Min(0f)] private float edgeRadius = 0.05f;
    [SerializeField] private Vector2[] localPoints = Array.Empty<Vector2>();

    [Header("Transform")]
    [SerializeField] private VertexTransformMode vertexTransformMode = VertexTransformMode.FullTransform;

    [HideInInspector] public int lastCheckedFrame = -1;

    private Bounds _worldBounds;
    private Vector2[] _cachedWorldPoints;
    private bool _isDirty = true;
    private Transform _cachedTransform;

    private Vector3 _lastPosition;
    private Quaternion _lastRotation;
    private Vector3 _lastLossyScale;

    public EntityLayer Layer => layer;
    public float EdgeRadius => edgeRadius;
    
    // Property kích hoạt MarkDirty mỗi khi có sự thay đổi từ Code hoặc Editor
    public Vector2[] LocalPoints 
    { 
        get => localPoints; 
        set { localPoints = value; MarkDirty(); } 
    }
    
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
        if (edgeRadius < 0f) edgeRadius = 0f;
        if (localPoints == null) localPoints = Array.Empty<Vector2>();
        MarkDirty();
    }

    public void MarkDirty()
    {
        _isDirty = true;
    }

    private void CacheTransform()
    {
        if (_cachedTransform == null) _cachedTransform = transform;
    }

    private bool HasTransformChanged()
    {
        if (_cachedTransform == null) _cachedTransform = transform;
        if (_isDirty) return true;
        if (_cachedTransform.position != _lastPosition) return true;
        if (_cachedTransform.rotation != _lastRotation) return true;
        if (_cachedTransform.lossyScale != _lastLossyScale) return true;
        return false;
    }

    private void UpdateCachedTransformState()
    {
        if (_cachedTransform == null) _cachedTransform = transform;
        _lastPosition = _cachedTransform.position;
        _lastRotation = _cachedTransform.rotation;
        _lastLossyScale = _cachedTransform.lossyScale;
    }

    public Vector2[] GetWorldPoints()
    {
        if (localPoints == null || localPoints.Length == 0)
            return Array.Empty<Vector2>();

        CacheTransform();

        if (_cachedWorldPoints == null || _cachedWorldPoints.Length != localPoints.Length)
        {
            _cachedWorldPoints = new Vector2[localPoints.Length];
            _isDirty = true;
        }

        if (HasTransformChanged()) RebuildWorldState();

        return _cachedWorldPoints;
    }

    public Bounds GetWorldBounds()
    {
        CacheTransform();
        if (HasTransformChanged()) RebuildWorldState();
        return _worldBounds;
    }

    private void RebuildWorldState()
    {
        if (_cachedTransform == null) _cachedTransform = transform;

        if (_cachedWorldPoints == null || _cachedWorldPoints.Length != localPoints.Length)
            _cachedWorldPoints = new Vector2[localPoints.Length];

        if (localPoints.Length == 0)
        {
            _worldBounds = new Bounds(_cachedTransform.position, Vector3.zero);
            _isDirty = false;
            UpdateCachedTransformState();
            return;
        }

        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;

        for (int i = 0; i < localPoints.Length; i++)
        {
            Vector2 worldPt = TransformLocalPoint(localPoints[i]);
            _cachedWorldPoints[i] = worldPt;
            min = Vector2.Min(min, worldPt);
            max = Vector2.Max(max, worldPt);
        }

        float padding = edgeRadius;
        if (vertexTransformMode == VertexTransformMode.FullTransform)
        {
            Vector3 s = _cachedTransform.lossyScale;
            float maxScale = Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y));
            padding *= maxScale;
        }

        min -= new Vector2(padding, padding);
        max += new Vector2(padding, padding);

        Vector2 center = (min + max) * 0.5f;
        Vector2 size = max - min;
        _worldBounds = new Bounds(new Vector3(center.x, center.y, _cachedTransform.position.z), new Vector3(size.x, size.y, 0.1f));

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

    public void GetWorldSegments(out Vector2[] starts, out Vector2[] ends)
    {
        Vector2[] worldPts = GetWorldPoints();
        if (worldPts == null || worldPts.Length < 2)
        {
            starts = Array.Empty<Vector2>();
            ends = Array.Empty<Vector2>();
            return;
        }

        int count = worldPts.Length - 1;
        starts = new Vector2[count];
        ends = new Vector2[count];

        for (int i = 0; i < count; i++)
        {
            starts[i] = worldPts[i];
            ends[i] = worldPts[i + 1];
        }
    }

    private void OnDrawGizmos() { DrawGizmos(false); }
    private void OnDrawGizmosSelected() { DrawGizmos(true); }

    private void DrawGizmos(bool selected)
    {
        CacheTransform();
        Vector2[] worldPts = GetWorldPoints();
        if (worldPts == null || worldPts.Length == 0) return;

        Gizmos.color = selected ? Color.yellow : new Color(0f, 1f, 1f, 0.5f);

        float padding = edgeRadius;
        if (vertexTransformMode == VertexTransformMode.FullTransform)
        {
            Vector3 s = _cachedTransform.lossyScale;
            float scale = Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y));
            padding *= scale;
        }

        int count = worldPts.Length;
        for (int i = 0; i < count; i++)
        {
            Vector3 current = new Vector3(worldPts[i].x, worldPts[i].y, _cachedTransform.position.z);
            if (selected) Gizmos.DrawSphere(current, 0.04f);

            if (i < count - 1)
            {
                Vector3 next = new Vector3(worldPts[i + 1].x, worldPts[i + 1].y, _cachedTransform.position.z);
                Gizmos.DrawLine(current, next);

                if (padding > 0f)
                {
                    Gizmos.DrawWireSphere(current, padding);
                    if (i == count - 2) Gizmos.DrawWireSphere(next, padding);
                }
            }
        }
    }
}