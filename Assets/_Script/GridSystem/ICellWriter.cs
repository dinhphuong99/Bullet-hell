using UnityEngine;

public interface ICellWriter
{
    /// <summary> Return true if registered successfully (false if out-of-bounds or other rejection). </summary>
    bool RegisterOccupant(GridPosition pos, UnityEngine.GameObject occupant);

    /// <summary> Return true if unregistered (false if out-of-bounds / not found). </summary>
    bool UnregisterOccupant(GridPosition pos, UnityEngine.GameObject occupant);
}