using System;
using System.Collections.Generic;
using UnityEngine;

public class GridOccupant : MonoBehaviour
{
    [SerializeField] private Vector2[] localSamplePoints = new Vector2[] { Vector2.zero };

    [Header("Thresholds")]
    [SerializeField] private float positionThreshold = 0.1f;
    [SerializeField] private float rotationThresholdDegrees = 5f;
    [SerializeField] private float scaleThreshold = 0.01f;

    private readonly HashSet<GridPosition> _currentCells = new HashSet<GridPosition>();
    private readonly HashSet<GridPosition> _tempCells = new HashSet<GridPosition>();

    private GridManager _gridManager;

    private Vector3 _lastPosition;
    private float _lastRotation;
    private Vector3 _lastScale;

    private bool _pointsDirty = true;

    private void Awake()
    {
        _gridManager = FindObjectOfType<GridManager>();
        if (_gridManager == null)
            Debug.LogError("GridOccupant requires a GridManager in the scene.", this);
    }

    private void OnEnable()
    {
        if (_gridManager == null) return;
        UpdateIfNeeded(force: true);
    }

    private void OnDisable()
    {
        if (_gridManager == null) return;

        foreach (var pos in _currentCells)
            _gridManager.UnregisterOccupant(pos, gameObject);

        _currentCells.Clear();
    }

    private void Update()
    {
        UpdateIfNeeded();
    }

    public void SetLocalSamplePoints(Vector2[] points)
    {
        if (points == null || points.Length == 0)
            localSamplePoints = new Vector2[] { Vector2.zero };
        else
            localSamplePoints = points;

        _pointsDirty = true;
        UpdateIfNeeded(force: true);
    }

    private bool SignificantChange()
    {
        if (Vector3.Distance(transform.position, _lastPosition) > positionThreshold) return true;
        if (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, _lastRotation)) > rotationThresholdDegrees) return true;
        if ((transform.localScale - _lastScale).magnitude > scaleThreshold) return true;
        return false;
    }

    private void SnapshotTransform()
    {
        _lastPosition = transform.position;
        _lastRotation = transform.eulerAngles.z;
        _lastScale = transform.localScale;
    }

    private void UpdateIfNeeded(bool force = false)
    {
        if (_gridManager == null) return;

        if (!force && !_pointsDirty && !SignificantChange())
            return;

        var newCells = SampleToGridPositions();
        ApplyDifferentialUpdate(newCells);

        _pointsDirty = false;
        SnapshotTransform();
    }

    private HashSet<GridPosition> SampleToGridPositions()
    {
        _tempCells.Clear();

        foreach (var localPoint in localSamplePoints)
        {
            Vector3 worldPoint = transform.TransformPoint(localPoint);
            var gp = _gridManager.WorldToGrid(worldPoint);
            _tempCells.Add(gp);
        }

        return _tempCells;
    }

    private void ApplyDifferentialUpdate(HashSet<GridPosition> newCells)
    {
        var removed = new List<GridPosition>();
        var added = new List<GridPosition>();

        foreach (var old in _currentCells)
            if (!newCells.Contains(old)) removed.Add(old);

        foreach (var n in newCells)
            if (!_currentCells.Contains(n)) added.Add(n);

        foreach (var pos in removed)
            _gridManager.UnregisterOccupant(pos, gameObject);

        foreach (var pos in added)
            _gridManager.RegisterOccupant(pos, gameObject);

        _currentCells.Clear();
        foreach (var n in newCells)
            _currentCells.Add(n);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        if (localSamplePoints == null) return;

        foreach (var p in localSamplePoints)
        {
            var wp = transform.TransformPoint(p);
            Gizmos.DrawSphere(wp, 0.05f);
        }
    }
}