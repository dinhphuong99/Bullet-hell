using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ShapeData))]
[RequireComponent(typeof(GridOccupant))]
public class ShapeGridSync : MonoBehaviour
{
    [Header("Circle Sampling")]
    [SerializeField, Range(4, 32)]
    private int baseCircleSampleCount = 8;

    [SerializeField]
    private bool adaptiveSampling = true;

    [SerializeField]
    private bool includeCenter = true;

    private ShapeData _shape;
    private GridOccupant _occupant;

    private Vector2[] _cachedPoints;

    private static FieldInfo _samplePointsField;
    private static MethodInfo _samplePointsSetter;

    private float _lastRadius;
    private Vector2 _lastCenterOffset;
    private int _lastVertexCount;
    private int _lastPolygonHash;
    private ShapeData.ShapeType _lastType;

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

    private void CacheComponents()
    {
        if (_shape == null) _shape = GetComponent<ShapeData>();
        if (_occupant == null) _occupant = GetComponent<GridOccupant>();
    }

    private void CacheReflection()
    {
        if (_samplePointsSetter != null || _samplePointsField != null)
            return;

        BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        _samplePointsSetter =
            typeof(GridOccupant).GetMethod("SetLocalSamplePoints", flags, null, new[] { typeof(Vector2[]) }, null);

        if (_samplePointsSetter == null)
        {
            _samplePointsSetter =
                typeof(GridOccupant).GetMethod("SetSamplePoints", flags, null, new[] { typeof(Vector2[]) }, null);
        }

        if (_samplePointsField == null)
        {
            _samplePointsField = typeof(GridOccupant).GetField("localSamplePoints", flags);
        }
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying)
            return;

        if (NeedsResync())
            SyncRuntime();
    }

    private bool NeedsResync()
    {
        if (_shape == null)
            return false;

        if (_shape.Type != _lastType)
            return true;

        if (_shape.Type == ShapeData.ShapeType.Circle)
        {
            if (!Mathf.Approximately(_shape.Radius, _lastRadius))
                return true;

            if (_shape.CenterOffset != _lastCenterOffset)
                return true;
        }
        else
        {
            Vector2[] verts = _shape.LocalVertices;
            int count = verts != null ? verts.Length : 0;

            if (count != _lastVertexCount)
                return true;

            if (GetPolygonHash(verts) != _lastPolygonHash)
                return true;
        }

        return false;
    }

    private void SyncRuntime()
    {
        if (_shape == null || _occupant == null)
            return;

        CacheReflection();
        if (_samplePointsSetter == null && _samplePointsField == null)
            return;

        GeneratePoints();
        ApplyPointsToOccupant(_cachedPoints);
        CacheState();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying)
            return;

        CacheComponents();
        CacheReflection();

        if (_shape == null || _occupant == null)
            return;

        GeneratePoints();
        ApplyPointsToOccupant(_cachedPoints);
        CacheState();
    }
#endif

    private void ApplyPointsToOccupant(Vector2[] points)
    {
        if (_occupant == null || points == null)
            return;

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

    private void GeneratePoints()
    {
        if (_shape.Type == ShapeData.ShapeType.Circle)
        {
            GenerateCirclePoints(_shape.Radius, _shape.CenterOffset);
        }
        else
        {
            UsePolygonPoints();
        }
    }

    private void GenerateCirclePoints(float radius, Vector2 centerOffset)
    {
        int sampleCount = baseCircleSampleCount;

        if (adaptiveSampling)
        {
            sampleCount = Mathf.Clamp(
                Mathf.CeilToInt(radius * 4f),
                6,
                32
            );
        }

        int total = sampleCount + (includeCenter ? 1 : 0);

        if (_cachedPoints == null || _cachedPoints.Length != total)
            _cachedPoints = new Vector2[total];

        int index = 0;

        if (includeCenter)
            _cachedPoints[index++] = centerOffset;

        for (int i = 0; i < sampleCount; i++)
        {
            float angle = (i / (float)sampleCount) * Mathf.PI * 2f;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            _cachedPoints[index++] = centerOffset + dir * radius;
        }
    }

    private void UsePolygonPoints()
    {
        Vector2[] verts = _shape.LocalVertices;

        if (verts == null || verts.Length == 0)
        {
            _cachedPoints = new Vector2[] { Vector2.zero };
            return;
        }

        if (_cachedPoints == null || _cachedPoints.Length != verts.Length)
            _cachedPoints = new Vector2[verts.Length];

        System.Array.Copy(verts, _cachedPoints, verts.Length);
    }

    private void CacheState()
    {
        _lastType = _shape.Type;

        if (_shape.Type == ShapeData.ShapeType.Circle)
        {
            _lastRadius = _shape.Radius;
            _lastCenterOffset = _shape.CenterOffset;
        }
        else
        {
            Vector2[] verts = _shape.LocalVertices;
            _lastVertexCount = verts != null ? verts.Length : 0;
            _lastPolygonHash = GetPolygonHash(verts);
        }
    }

    private int GetPolygonHash(Vector2[] verts)
    {
        if (verts == null || verts.Length == 0)
            return 0;

        unchecked
        {
            int hash = 17;
            for (int i = 0; i < verts.Length; i++)
            {
                hash = hash * 31 + verts[i].x.GetHashCode();
                hash = hash * 31 + verts[i].y.GetHashCode();
            }
            return hash;
        }
    }
}