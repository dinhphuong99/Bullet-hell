using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class GridCollisionResolver : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    private readonly HashSet<GameObject> _checkedObjects = new HashSet<GameObject>();

    public bool Resolve(
        Vector2 start,
        Vector2 bulletVelocity,
        float dt,
        float bulletRadius,
        EntityLayer mask,
        GameObject owner,
        Faction ownerFaction,
        out HitResult hit,
        out GameObject hitObj)
    {
        hit = default;
        hit.t = 1.1f;
        hitObj = null;

        if (gridManager == null)
            return false;

        Vector2 absoluteEnd = start + bulletVelocity * dt;

        Vector2 bulletMin =
            Vector2.Min(start, absoluteEnd) -
            new Vector2(bulletRadius, bulletRadius);

        Vector2 bulletMax =
            Vector2.Max(start, absoluteEnd) +
            new Vector2(bulletRadius, bulletRadius);

        GridPosition startGrid = gridManager.WorldToGrid(start);
        GridPosition endGrid = gridManager.WorldToGrid(absoluteEnd);

        List<GridPosition> pathCells =
            GetGridLine(startGrid, endGrid);

        _checkedObjects.Clear();

        bool hasHit = false;
        float bestT = 1.1f;

        foreach (GridPosition pos in pathCells)
        {
            Cell cell = gridManager.GetCell(pos);

            if (cell == null || cell.IsEmpty)
                continue;

            foreach (GameObject obj in cell.Occupants)
            {
                if (obj == null)
                    continue;

                if (!obj.activeInHierarchy)
                    continue;

                if (obj == owner)
                    continue;

                if (!_checkedObjects.Add(obj))
                    continue;

                ShapeData shape =
                    obj.GetComponent<ShapeData>();

                EdgeColliderData edgeCol =
                    obj.GetComponent<EdgeColliderData>();

                bool hasValidShape =
                    shape != null &&
                    (mask & shape.Layer) != 0;

                bool hasValidEdge =
                    edgeCol != null &&
                    (mask & edgeCol.Layer) != 0;

                if (!hasValidShape && !hasValidEdge)
                    continue;

                Vector2 targetVelocity = Vector2.zero;

                IMover mover = obj.GetComponent<IMover>();
                if (mover != null)
                {
                    targetVelocity = mover.Velocity;
                }

                Vector2 relativeVelocity =
                    bulletVelocity - targetVelocity;

                Vector2 relativeEnd =
                    start + relativeVelocity * dt;

                HitResult currentHit = default;
                bool collided = false;

                // =====================================
                // SHAPE DATA
                // =====================================

                if (hasValidShape)
                {
                    if (shape.Type == ShapeData.ShapeType.Circle)
                    {
                        collided =
                            Collision2DUtil.SweptCircleVsCircle(
                                start,
                                relativeEnd,
                                bulletRadius,
                                shape.GetWorldCenter(),
                                shape.GetWorldRadius(),
                                out currentHit
                            );
                    }
                    else if (shape.Type == ShapeData.ShapeType.ConvexPolygon)
                    {
                        Vector2[] worldVerts =
                            shape.GetWorldVertices();

                        if (worldVerts != null &&
                            worldVerts.Length >= 3)
                        {
                            collided =
                                Collision2DUtil.SweptCircleVsPolygon(
                                    start,
                                    relativeEnd,
                                    bulletRadius,
                                    worldVerts,
                                    out currentHit
                                );
                        }
                    }
                }

                // =====================================
                // EDGE COLLIDER
                // =====================================

                if (hasValidEdge)
                {
                    Bounds edgeBounds =
                        edgeCol.GetWorldBounds();

                    if (AABBOverlap(
                        bulletMin,
                        bulletMax,
                        edgeBounds.min,
                        edgeBounds.max))
                    {
                        edgeCol.GetWorldSegments(
                            out Vector2[] starts,
                            out Vector2[] ends);

                        for (int i = 0; i < starts.Length; i++)
                        {
                            if (SweptCircleVsSegment(
                                start,
                                relativeEnd,
                                bulletRadius,
                                starts[i],
                                ends[i],
                                edgeCol.EdgeRadius,
                                out HitResult segmentHit))
                            {
                                if (!collided ||
                                    segmentHit.t < currentHit.t)
                                {
                                    currentHit = segmentHit;
                                    collided = true;
                                }
                            }
                        }
                    }
                }

                if (collided && currentHit.t < bestT)
                {
                    bestT = currentHit.t;
                    hit = currentHit;
                    hitObj = obj;
                    hasHit = true;
                }
            }

            if (hasHit && bestT <= 1.0f)
                break;
        }

        return hasHit;
    }

    // =====================================================
    // SWEPT CIRCLE VS SEGMENT
    // =====================================================

    private static bool SweptCircleVsSegment(
        Vector2 start,
        Vector2 end,
        float radius,
        Vector2 segA,
        Vector2 segB,
        float edgeRadius,
        out HitResult hit)
    {
        hit = default;
        hit.t = 1.1f;

        Vector2 dir = end - start;

        float length = dir.magnitude;

        if (length <= Mathf.Epsilon)
            return false;

        Vector2 dirNorm = dir / length;

        Vector2 edge = segB - segA;

        Vector2 normal =
            SafeNormalize(new Vector2(-edge.y, edge.x));

        float combinedRadius =
            radius + edgeRadius;

        Vector2 offsetA =
            segA + normal * combinedRadius;

        Vector2 offsetB =
            segB + normal * combinedRadius;

        if (RaycastSegment(
            start,
            dir,
            offsetA,
            offsetB,
            out float t))
        {
            hit.t = t;

            if (Vector2.Dot(normal, start - segA) < 0f)
            {
                normal = -normal;
            }

            hit.normal = normal;

            return true;
        }

        // Cap A
        if (Collision2DUtil.SweptCircleVsCircle(
            start,
            end,
            radius,
            segA,
            edgeRadius,
            out HitResult capA))
        {
            hit = capA;
            return true;
        }

        // Cap B
        if (Collision2DUtil.SweptCircleVsCircle(
            start,
            end,
            radius,
            segB,
            edgeRadius,
            out HitResult capB))
        {
            hit = capB;
            return true;
        }

        return false;
    }

    // =====================================================
    // RAYCAST SEGMENT
    // =====================================================

    private static bool RaycastSegment(
        Vector2 origin,
        Vector2 dir,
        Vector2 p1,
        Vector2 p2,
        out float t)
    {
        t = 1f;

        Vector2 s2 = p2 - p1;

        float denom =
            (-dir.x * s2.y + dir.y * s2.x);

        if (Mathf.Abs(denom) < 1e-6f)
            return false;

        float s =
            (-dir.y * (origin.x - p1.x) +
             dir.x * (origin.y - p1.y)) / denom;

        float rayT =
            (s2.x * (origin.y - p1.y) -
             s2.y * (origin.x - p1.x)) / denom;

        if (s >= 0f &&
            s <= 1f &&
            rayT >= 0f &&
            rayT <= 1f)
        {
            t = rayT;
            return true;
        }

        return false;
    }

    // =====================================================
    // AABB
    // =====================================================

    private static bool AABBOverlap(
        Vector2 minA,
        Vector2 maxA,
        Vector2 minB,
        Vector2 maxB)
    {
        return
            minA.x <= maxB.x &&
            maxA.x >= minB.x &&
            minA.y <= maxB.y &&
            maxA.y >= minB.y;
    }

    // =====================================================
    // SAFE NORMALIZE
    // =====================================================

    private static Vector2 SafeNormalize(Vector2 v)
    {
        float magSq = v.sqrMagnitude;

        if (magSq <= Mathf.Epsilon)
            return Vector2.up;

        return v / Mathf.Sqrt(magSq);
    }

    // =====================================================
    // GRID LINE
    // =====================================================

    private List<GridPosition> GetGridLine(
        GridPosition p0,
        GridPosition p1)
    {
        List<GridPosition> points =
            new List<GridPosition>();

        int dx = Mathf.Abs(p1.x - p0.x);
        int dy = Mathf.Abs(p1.y - p0.y);

        int sx = p0.x < p1.x ? 1 : -1;
        int sy = p0.y < p1.y ? 1 : -1;

        int err = dx - dy;

        int x = p0.x;
        int y = p0.y;

        int maxIterations =
            Mathf.Max(dx, dy) + 2;

        int iterations = 0;

        while (iterations < maxIterations)
        {
            points.Add(new GridPosition(x, y));

            if (x == p1.x && y == p1.y)
                break;

            int e2 = 2 * err;

            if (e2 > -dy)
            {
                err -= dy;
                x += sx;
            }

            if (e2 < dx)
            {
                err += dx;
                y += sy;
            }

            iterations++;
        }

        return points;
    }
}