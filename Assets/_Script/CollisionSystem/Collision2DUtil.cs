using UnityEngine;

// --- DỮ LIỆU TRẢ VỀ CŨ ---
public struct HitResult
{
    public float t;
    public Vector2 normal;
}

// --- DỮ LIỆU TRẢ VỀ MỚI (CHO BLOCKING/SLIDING) ---
public struct CollisionHit
{
    public bool isColliding;
    public Vector2 normal; // Hướng đẩy ra
    public float depth;    // Quãng đường cần đẩy ra
}

public static class Collision2DUtil
{
    // ==========================================
    // PHẦN MỚI: TÍNH TOÁN ĐẨY VA CHẠM (SAT & MTV)
    // ==========================================

    public static bool GetCircleVsCircleHit(Vector2 centerA, float radiusA, Vector2 centerB, float radiusB, out CollisionHit hit)
    {
        hit = default;
        Vector2 diff = centerA - centerB;
        float distanceSq = diff.sqrMagnitude;
        float radiusSum = radiusA + radiusB;

        if (distanceSq < radiusSum * radiusSum)
        {
            float distance = Mathf.Sqrt(distanceSq);
            hit.isColliding = true;
            hit.depth = radiusSum - distance;
            // Xử lý trường hợp 2 tâm trùng nhau hoàn toàn
            hit.normal = distance > 0f ? diff / distance : Vector2.up; 
            return true;
        }
        return false;
    }

    public static bool GetCircleVsPolygonHit(Vector2 circleCenter, float circleRadius, Vector2[] poly, out CollisionHit hit)
    {
        hit = new CollisionHit { isColliding = false, depth = float.MaxValue };
        if (poly == null || poly.Length < 3) return false;

        float minSqrDistance = float.MaxValue;
        Vector2 closestVertex = Vector2.zero;

        // 1. Kiểm tra các trục pháp tuyến của đa giác
        for (int i = 0; i < poly.Length; i++)
        {
            Vector2 a = poly[i];
            Vector2 b = poly[(i + 1) % poly.Length];
            Vector2 edge = b - a;
            Vector2 axis = new Vector2(-edge.y, edge.x).normalized;

            ProjectPolygon(poly, axis, out float minPoly, out float maxPoly);

            float circleProjection = Vector2.Dot(circleCenter, axis);
            float minCircle = circleProjection - circleRadius;
            float maxCircle = circleProjection + circleRadius;

            if (minPoly >= maxCircle || minCircle >= maxPoly) return false;

            float overlap = Mathf.Min(maxPoly - minCircle, maxCircle - minPoly);
            if (overlap < hit.depth)
            {
                hit.depth = overlap;
                hit.normal = axis;
            }

            // Tìm đỉnh gần tâm hình tròn nhất để kiểm tra trục Voronoi
            float sqrDist = (circleCenter - a).sqrMagnitude;
            if (sqrDist < minSqrDistance)
            {
                minSqrDistance = sqrDist;
                closestVertex = a;
            }
        }

        // 2. Kiểm tra trục tạo bởi đỉnh gần nhất và tâm hình tròn
        Vector2 voronoiAxis = (circleCenter - closestVertex).normalized;
        if (voronoiAxis.sqrMagnitude > Mathf.Epsilon)
        {
            ProjectPolygon(poly, voronoiAxis, out float minPoly, out float maxPoly);

            float circleProjection = Vector2.Dot(circleCenter, voronoiAxis);
            float minCircle = circleProjection - circleRadius;
            float maxCircle = circleProjection + circleRadius;

            if (minPoly >= maxCircle || minCircle >= maxPoly) return false;

            float overlap = Mathf.Min(maxPoly - minCircle, maxCircle - minPoly);
            if (overlap < hit.depth)
            {
                hit.depth = overlap;
                hit.normal = voronoiAxis;
            }
        }

        hit.isColliding = true;

        // Đảm bảo hướng đẩy từ Polygon sang Circle
        Vector2 polyCenter = GetCentroid(poly);
        if (Vector2.Dot(hit.normal, circleCenter - polyCenter) < 0)
        {
            hit.normal = -hit.normal;
        }

        return true;
    }

    public static bool GetPolygonVsPolygonHit(Vector2[] polyA, Vector2[] polyB, out CollisionHit hit)
    {
        hit = new CollisionHit { isColliding = false, depth = float.MaxValue };

        if (!CheckSAT(polyA, polyB, ref hit)) return false;
        if (!CheckSAT(polyB, polyA, ref hit)) return false;

        hit.isColliding = true;

        // Đảm bảo normal hướng từ B đẩy A ra ngoài
        Vector2 centerA = GetCentroid(polyA);
        Vector2 centerB = GetCentroid(polyB);
        if (Vector2.Dot(hit.normal, centerA - centerB) < 0)
        {
            hit.normal = -hit.normal;
        }

        return true;
    }

    private static bool CheckSAT(Vector2[] polyA, Vector2[] polyB, ref CollisionHit hit)
    {
        for (int i = 0; i < polyA.Length; i++)
        {
            Vector2 va = polyA[i];
            Vector2 vb = polyA[(i + 1) % polyA.Length];
            Vector2 edge = vb - va;
            Vector2 axis = new Vector2(-edge.y, edge.x).normalized;

            ProjectPolygon(polyA, axis, out float minA, out float maxA);
            ProjectPolygon(polyB, axis, out float minB, out float maxB);

            if (minA >= maxB || minB >= maxA) return false; 

            float axisOverlap = Mathf.Min(maxA - minB, maxB - minA);
            if (axisOverlap < hit.depth)
            {
                hit.depth = axisOverlap;
                hit.normal = axis;
            }
        }
        return true;
    }

    private static void ProjectPolygon(Vector2[] poly, Vector2 axis, out float min, out float max)
    {
        min = float.MaxValue;
        max = float.MinValue;
        for (int i = 0; i < poly.Length; i++)
        {
            float dot = Vector2.Dot(poly[i], axis);
            if (dot < min) min = dot;
            if (dot > max) max = dot;
        }
    }

    private static Vector2 GetCentroid(Vector2[] poly)
    {
        Vector2 sum = Vector2.zero;
        for (int i = 0; i < poly.Length; i++) sum += poly[i];
        return sum / poly.Length;
    }

    // ==========================================
    // PHẦN CŨ CỦA BẠN (Đã tối ưu & Giữ nguyên)
    // ==========================================

    public static bool CircleVsCircle(Vector2 a, float r1, Vector2 b, float r2)
    {
        float r = r1 + r2;
        return (a - b).sqrMagnitude <= r * r;
    }

    public static bool PointInConvexPolygon(Vector2 p, Vector2[] poly)
    {
        if (poly == null || poly.Length < 3) return false;
        bool hasNeg = false;
        bool hasPos = false;
        for (int i = 0; i < poly.Length; i++)
        {
            Vector2 a = poly[i];
            Vector2 b = poly[(i + 1) % poly.Length];
            float cross = (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
            if (cross < 0f) hasNeg = true;
            if (cross > 0f) hasPos = true;
            if (hasNeg && hasPos) return false;
        }
        return true;
    }

    public static Vector2 ClosestPointOnSegment(Vector2 a, Vector2 b, Vector2 p)
    {
        Vector2 ab = b - a;
        float denom = Vector2.Dot(ab, ab);
        if (denom <= Mathf.Epsilon) return a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / denom);
        return a + ab * t;
    }

    public static bool CircleVsConvexPolygon(Vector2 center, float radius, Vector2[] poly)
    {
        if (poly == null || poly.Length < 3) return false;
        if (PointInConvexPolygon(center, poly)) return true;
        float rSq = radius * radius;
        for (int i = 0; i < poly.Length; i++)
        {
            Vector2 a = poly[i];
            Vector2 b = poly[(i + 1) % poly.Length];
            if ((center - ClosestPointOnSegment(a, b, center)).sqrMagnitude <= rSq) return true;
        }
        return false;
    }

    public static bool SweptCircleVsCircle(Vector2 start, Vector2 end, float r1, Vector2 targetPos, float r2, out HitResult hit)
    {
        hit = default; hit.t = 1.1f;
        Vector2 v = end - start; Vector2 m = start - targetPos; float r = r1 + r2;
        float a = Vector2.Dot(v, v); float c = Vector2.Dot(m, m) - r * r;

        if (c <= 0f) { hit.t = 0f; hit.normal = SafeNormalize(start - targetPos); return true; }
        if (a <= Mathf.Epsilon) return false;

        float b = 2f * Vector2.Dot(m, v);
        float disc = b * b - 4f * a * c;

        if (disc < 0f) return false;

        float t0 = (-b - Mathf.Sqrt(disc)) / (2f * a);
        if (t0 < 0f || t0 > 1f) return false;

        hit.t = t0;
        hit.normal = SafeNormalize((start + v * t0) - targetPos);
        return true;
    }

    public static bool SweptCircleVsPolygon(Vector2 start, Vector2 end, float radius, Vector2[] poly, out HitResult hit)
    {
        hit = default; hit.t = 1.1f;
        if (poly == null || poly.Length < 3) return false;

        if (PointInConvexPolygon(start, poly))
        {
            hit.t = 0f; hit.normal = EstimateInsideNormal(start, poly); return true;
        }

        Vector2 dir = end - start;
        if (dir.sqrMagnitude <= Mathf.Epsilon) return false;

        float winding = SignedArea(poly) >= 0f ? 1f : -1f;
        bool found = false; float bestT = 1.1f; Vector2 bestNormal = Vector2.up;

        for (int i = 0; i < poly.Length; i++)
        {
            Vector2 p1 = poly[i]; Vector2 p2 = poly[(i + 1) % poly.Length];
            Vector2 outward = GetOutwardNormal(p2 - p1, winding);

            if (RaycastSegment(start, dir, p1 + outward * radius, p2 + outward * radius, out float tEdge))
            {
                if (tEdge < bestT) { bestT = tEdge; bestNormal = outward; found = true; }
            }

            if (SweptCircleVsCircle(start, end, 0f, p1, radius, out HitResult cap))
            {
                if (cap.t < bestT) { bestT = cap.t; bestNormal = cap.normal; found = true; }
            }
        }

        if (!found) return false;
        hit.t = bestT; hit.normal = SafeNormalize(bestNormal);
        return true;
    }

    private static bool RaycastSegment(Vector2 origin, Vector2 dir, Vector2 p1, Vector2 p2, out float t)
    {
        t = 1f; Vector2 s2 = p2 - p1;
        float denom = (-dir.x * s2.y + dir.y * s2.x);
        if (Mathf.Abs(denom) < 1e-6f) return false;

        float s = (-dir.y * (origin.x - p1.x) + dir.x * (origin.y - p1.y)) / denom;
        float _t = (s2.x * (origin.y - p1.y) - s2.y * (origin.x - p1.x)) / denom;

        if (s >= 0f && s <= 1f && _t >= 0f && _t <= 1f) { t = _t; return true; }
        return false;
    }

    private static float SignedArea(Vector2[] poly)
    {
        float area = 0f;
        for (int i = 0; i < poly.Length; i++)
        {
            Vector2 a = poly[i]; Vector2 b = poly[(i + 1) % poly.Length];
            area += (a.x * b.y) - (b.x * a.y);
        }
        return area * 0.5f;
    }

    private static Vector2 GetOutwardNormal(Vector2 edge, float windingSign)
    {
        Vector2 n = windingSign >= 0f ? new Vector2(edge.y, -edge.x) : new Vector2(-edge.y, edge.x);
        return SafeNormalize(n);
    }

    private static Vector2 EstimateInsideNormal(Vector2 point, Vector2[] poly)
    {
        float winding = SignedArea(poly) >= 0f ? 1f : -1f;
        float bestDistSq = float.MaxValue; Vector2 bestNormal = Vector2.up;

        for (int i = 0; i < poly.Length; i++)
        {
            Vector2 a = poly[i]; Vector2 b = poly[(i + 1) % poly.Length];
            Vector2 closest = ClosestPointOnSegment(a, b, point);
            float distSq = (point - closest).sqrMagnitude;

            if (distSq < bestDistSq)
            {
                bestDistSq = distSq; bestNormal = GetOutwardNormal(b - a, winding);
            }
        }
        return SafeNormalize(bestNormal);
    }

    private static Vector2 SafeNormalize(Vector2 v)
    {
        float magSq = v.sqrMagnitude;
        return magSq <= Mathf.Epsilon ? Vector2.up : v / Mathf.Sqrt(magSq);
    }
}