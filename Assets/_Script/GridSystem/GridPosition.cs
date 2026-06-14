using System;
using UnityEngine;

[Serializable]
public struct GridPosition : IEquatable<GridPosition>
{
    public int x;
    public int y;

    public GridPosition(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public bool Equals(GridPosition other) => x == other.x && y == other.y;
    public override bool Equals(object obj) => obj is GridPosition gp && Equals(gp);
    public override int GetHashCode() => (x * 397) ^ y;

    public static implicit operator Vector2Int(GridPosition gp) => new Vector2Int(gp.x, gp.y);
    public static implicit operator GridPosition(Vector2Int v) => new GridPosition(v.x, v.y);

    public override string ToString() => $"({x},{y})";
}