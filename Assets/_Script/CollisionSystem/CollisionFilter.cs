using UnityEngine;

public static class CollisionFilter
{
    public static bool Matches(EntityLayer mask, EntityLayer layer)
    {
        return ((int)mask & (int)layer) != 0;
    }
}