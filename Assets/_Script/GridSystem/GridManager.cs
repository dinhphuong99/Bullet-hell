using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class GridManager : MonoBehaviour, ICellReader, ICellWriter
{
    [Header("Grid Settings")]
    [SerializeField] private int rows = 100;
    [SerializeField] private int columns = 100;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector2 origin = Vector2.zero;

    // Cell factory for DI / testability
    public Func<GridPosition, Cell> cellFactory = pos => new Cell(pos);

    // Core storage
    private readonly Dictionary<GridPosition, Cell> _cells = new Dictionary<GridPosition, Cell>();
    private readonly object _syncRoot = new object();

    // Deferred cleanup and batched events
    private readonly HashSet<GridPosition> _cellsToRemove = new HashSet<GridPosition>();
    private readonly List<CellChangeEvent> _pendingCellEvents = new List<CellChangeEvent>(256);

    // Batched event to reduce event storm
    public event Action<List<CellChangeEvent>> OnCellChangesBatched;

    #region Public API - Coordinate conversions & bounds

    public bool IsValidPosition(GridPosition pos)
    {
        return pos.x >= 0 && pos.x < columns && pos.y >= 0 && pos.y < rows;
    }

    public GridPosition WorldToGrid(Vector3 worldPosition)
    {
        var localX = worldPosition.x - origin.x;
        var localY = worldPosition.y - origin.y;
        var col = Mathf.FloorToInt(localX / cellSize);
        var row = Mathf.FloorToInt(localY / cellSize);
        return new GridPosition(col, row);
    }

    public Vector3 GridToWorld(GridPosition pos)
    {
        float x = origin.x + pos.x * cellSize + cellSize * 0.5f;
        float y = origin.y + pos.y * cellSize + cellSize * 0.5f;
        return new Vector3(x, y, 0f);
    }

    #endregion

    #region Internal helpers

    private Cell GetOrCreateCellInternal(GridPosition pos)
    {
        if (!IsValidPosition(pos)) return null;
        if (!_cells.TryGetValue(pos, out var cell))
        {
            cell = cellFactory != null ? cellFactory(pos) : new Cell(pos);
            _cells.Add(pos, cell);
        }
        return cell;
    }

    private Cell GetCellInternal(GridPosition pos)
    {
        _cells.TryGetValue(pos, out var cell);
        return cell;
    }

    private void MarkCellForRemovalIfEmpty(Cell cell)
    {
        if (cell == null) return;
        if (cell.IsEmpty)
            _cellsToRemove.Add(cell.Position);
    }

    #endregion

    #region ICellWriter

    public bool RegisterOccupant(GridPosition pos, GameObject occupant)
    {
        if (!IsValidPosition(pos))
        {
            Debug.LogWarning($"RegisterOccupant rejected: out-of-bounds {pos}", occupant);
            return false;
        }

        lock (_syncRoot)
        {
            var cell = GetOrCreateCellInternal(pos);
            if (cell == null) return false;
            var added = cell.Add(occupant);
            if (added)
            {
                // queue event
                _pendingCellEvents.Add(new CellChangeEvent(occupant, pos, true));
            }
            return added;
        }
    }

    public bool UnregisterOccupant(GridPosition pos, GameObject occupant)
    {
        if (!IsValidPosition(pos))
        {
            Debug.LogWarning($"UnregisterOccupant rejected: out-of-bounds {pos}", occupant);
            return false;
        }

        lock (_syncRoot)
        {
            var cell = GetCellInternal(pos);
            if (cell == null) return false;
            var removed = cell.Remove(occupant);
            if (removed)
            {
                MarkCellForRemovalIfEmpty(cell);
                _pendingCellEvents.Add(new CellChangeEvent(occupant, pos, false));
            }
            return removed;
        }
    }

    #endregion

    #region ICellReader

    public bool IsCellEmpty(GridPosition pos)
    {
        if (!IsValidPosition(pos)) return true;
        lock (_syncRoot)
        {
            var cell = GetCellInternal(pos);
            return cell == null || cell.IsEmpty;
        }
    }

    public bool CellContainsTag(GridPosition pos, string tag)
    {
        if (!IsValidPosition(pos)) return false;
        lock (_syncRoot)
        {
            var cell = GetCellInternal(pos);
            if (cell == null) return false;
            foreach (var o in cell.Occupants)
                if (o != null && o.CompareTag(tag)) return true;
            return false;
        }
    }

    public Cell GetCell(GridPosition pos)
    {
        if (!IsValidPosition(pos)) return null;
        lock (_syncRoot)
        {
            return GetCellInternal(pos);
        }
    }

    #endregion

    #region Batched cleanup & event dispatch

    // Called by Unity every frame after Update
    private void LateUpdate()
    {
        DispatchPendingEvents();
        PerformDeferredCleanup();
    }

    private void DispatchPendingEvents()
    {
        if (_pendingCellEvents.Count == 0) return;

        // Create a copy for listeners and clear the buffer quickly
        var toDispatch = new List<CellChangeEvent>(_pendingCellEvents);
        _pendingCellEvents.Clear();

        try
        {
            OnCellChangesBatched?.Invoke(toDispatch);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Exception while dispatching cell events: {ex}");
        }
    }

    private void PerformDeferredCleanup()
    {
        if (_cellsToRemove.Count == 0) return;

        lock (_syncRoot)
        {
            foreach (var pos in _cellsToRemove)
            {
                if (_cells.TryGetValue(pos, out var cell) && cell.IsEmpty)
                    _cells.Remove(pos);
            }
            _cellsToRemove.Clear();
        }
    }

    #endregion

    #region Debug & Utilities

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.grey;
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                var gp = new GridPosition(x, y);
                var center = GridToWorld(gp);
                Gizmos.DrawWireCube(center, new Vector3(cellSize, cellSize, 0f));
            }
        }

        // draw occupied cells
        lock (_syncRoot)
        {
            foreach (var kv in _cells)
            {
                if (kv.Value == null || kv.Value.IsEmpty) continue;
                var c = GridToWorld(kv.Key);
                Gizmos.color = Color.yellow;
                Gizmos.DrawCube(c, new Vector3(cellSize * 0.9f, cellSize * 0.9f, 0.01f));
            }
        }
    }

    #endregion
}

public readonly struct CellChangeEvent
{
    public readonly GameObject occupant;
    public readonly GridPosition position;
    public readonly bool entered;

    public CellChangeEvent(GameObject occupant, GridPosition pos, bool entered)
    {
        this.occupant = occupant;
        this.position = pos;
        this.entered = entered;
    }
}