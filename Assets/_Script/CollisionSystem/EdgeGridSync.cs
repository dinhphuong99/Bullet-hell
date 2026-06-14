using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EdgeColliderData))]
[RequireComponent(typeof(GridOccupant))]
public class EdgeGridSync : MonoBehaviour
{
    [Header("Sampling Settings")]
    [Tooltip("Khoảng cách lấy mẫu dọc theo đoạn thẳng để đăng ký vào Grid (Khuyến nghị 0.5 - 1.0)")]
    [SerializeField, Min(0.05f)] private float sampleSpacing = 0.5f;

    private EdgeColliderData _edge;
    private GridOccupant _occupant;
    private Vector2[] _cachedPoints;

    // Reflection y hệt ShapeGridSync
    private static FieldInfo _samplePointsField;
    private static MethodInfo _samplePointsSetter;

    private int _lastVertexCount;
    private int _lastPointsHash;
    private float _lastRadius;

    private void Awake()
    {
        CacheComponents();
        CacheReflection();
        SyncRuntime();
    }

    private void OnEnable()
    {
        CacheComponents();
        CacheReflection();
        SyncRuntime();
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying) return;

        if (HasStructureChanged())
        {
            SyncRuntime();
        }
    }

    private void CacheComponents()
    {
        if (_edge == null) _edge = GetComponent<EdgeColliderData>();
        if (_occupant == null) _occupant = GetComponent<GridOccupant>();
    }

    private void CacheReflection()
    {
        if (_samplePointsSetter != null || _samplePointsField != null) return;

        BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        _samplePointsSetter = typeof(GridOccupant).GetMethod("SetLocalSamplePoints", flags, null, new[] { typeof(Vector2[]) }, null);
        if (_samplePointsSetter == null)
        {
            _samplePointsSetter = typeof(GridOccupant).GetMethod("SetSamplePoints", flags, null, new[] { typeof(Vector2[]) }, null);
        }

        if (_samplePointsField == null)
        {
            _samplePointsField = typeof(GridOccupant).GetField("localSamplePoints", flags);
        }
    }

    public void SyncRuntime()
    {
        if (_edge == null || _occupant == null) return;
        
        CacheReflection();
        if (_samplePointsSetter == null && _samplePointsField == null) return;

        Vector2[] localPoints = _edge.LocalPoints;
        if (localPoints == null || localPoints.Length == 0)
        {
            ApplyPointsToOccupant(new Vector2[] { Vector2.zero });
            CacheState();
            return;
        }

        // Tạo danh sách điểm để đăng ký vào Grid dọc theo các đoạn thẳng
        List<Vector2> sampledLocalPoints = new List<Vector2>();

        for (int i = 0; i < localPoints.Length; i++)
        {
            sampledLocalPoints.Add(localPoints[i]);

            if (i < localPoints.Length - 1)
            {
                Vector2 start = localPoints[i];
                Vector2 end = localPoints[i + 1];
                Vector2 segment = end - start;
                float distance = segment.magnitude;

                if (distance > sampleSpacing)
                {
                    int intermediateCount = Mathf.FloorToInt(distance / sampleSpacing);
                    Vector2 dir = segment.normalized;

                    for (int j = 1; j <= intermediateCount; j++)
                    {
                        Vector2 sample = start + dir * (j * sampleSpacing);
                        if (Vector2.Distance(sample, end) > 0.01f)
                        {
                            sampledLocalPoints.Add(sample);
                        }
                    }
                }
            }
        }

        _cachedPoints = sampledLocalPoints.ToArray();
        ApplyPointsToOccupant(_cachedPoints);
        CacheState();
    }

    private void ApplyPointsToOccupant(Vector2[] points)
    {
        if (_occupant == null || points == null) return;

        if (_samplePointsSetter != null)
        {
            _samplePointsSetter.Invoke(_occupant, new object[] { points });
            return;
        }

        if (_samplePointsField != null)
        {
            _samplePointsField.SetValue(_occupant, points);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying) return;
        CacheComponents();
        CacheReflection();
        if (_edge == null || _occupant == null) return;
        SyncRuntime();
    }
#endif

    private bool HasStructureChanged()
    {
        if (_edge == null) return false;
        
        Vector2[] localPoints = _edge.LocalPoints;
        int currentCount = localPoints != null ? localPoints.Length : 0;
        
        if (currentCount != _lastVertexCount) return true;
        if (!Mathf.Approximately(_edge.EdgeRadius, _lastRadius)) return true;
        if (GetPointsHash(localPoints) != _lastPointsHash) return true;
        
        return false;
    }

    private void CacheState()
    {
        Vector2[] localPoints = _edge.LocalPoints;
        _lastVertexCount = localPoints != null ? localPoints.Length : 0;
        _lastRadius = _edge.EdgeRadius;
        _lastPointsHash = GetPointsHash(localPoints);
    }

    private int GetPointsHash(Vector2[] points)
    {
        if (points == null || points.Length == 0) return 0;
        unchecked
        {
            int hash = 17;
            for (int i = 0; i < points.Length; i++)
            {
                hash = hash * 23 + points[i].GetHashCode();
            }
            return hash;
        }
    }
}