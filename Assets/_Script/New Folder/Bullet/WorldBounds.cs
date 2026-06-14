using UnityEngine;

[System.Serializable]
public struct WorldBounds
{
    public float minX, maxX, minY, maxY;

    public void UpdateBounds(Camera cam, float padding)
    {
        float vertSize = cam.orthographicSize;
        float horzSize = vertSize * cam.aspect;

        minX = -horzSize - padding;
        maxX = horzSize + padding;
        minY = -vertSize - padding;
        maxY = vertSize + padding;
    }

    public bool IsInBounds(Vector2 pos)
    {
        return pos.x >= minX && pos.x <= maxX && pos.y >= minY && pos.y <= maxY;
    }
}