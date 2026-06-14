using System.Collections.Generic;
using UnityEngine;

public class Cell
{
    public readonly GridPosition Position;
    private readonly HashSet<GameObject> _occupants = new HashSet<GameObject>();

    public Cell(GridPosition pos)
    {
        Position = pos;
    }

    public IReadOnlyCollection<GameObject> Occupants => _occupants;

    public bool IsEmpty => _occupants.Count == 0;

    public bool Add(GameObject obj)
    {
        if (obj == null) return false;
        return _occupants.Add(obj);
    }

    public bool Remove(GameObject obj)
    {
        if (obj == null) return false;
        return _occupants.Remove(obj);
    }

    public bool Contains(GameObject obj) => obj != null && _occupants.Contains(obj);
}