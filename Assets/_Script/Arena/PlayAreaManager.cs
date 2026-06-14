using UnityEngine;

public class PlayAreaManager : MonoBehaviour
{
    [Header("Fair Play Area (Fixed)")]
    [Tooltip("Chiều rộng cố định của vùng chơi để đảm bảo công bằng mọi màn hình")]
    public float playAreaWidth = 5.4f; 

    private Vector2 _minBounds;
    private Vector2 _maxBounds;
    private Camera _cam;

    private void Awake()
    {
        _cam = Camera.main;
        CalculateBounds();
    }

    // Tính toán giới hạn màn hình
    public void CalculateBounds()
    {
        if (_cam == null) return;

        float orthoSize = _cam.orthographicSize;
        float screenAspect = _cam.aspect;

        float currentHalfWidth = screenAspect * orthoSize;
        float finalHalfWidth = Mathf.Min(currentHalfWidth, playAreaWidth);

        _minBounds = new Vector2(-finalHalfWidth, -orthoSize);
        _maxBounds = new Vector2(finalHalfWidth, orthoSize);
    }

    // Hàm public để các Object khác gọi vào để xin giới hạn tọa độ
    public Vector2 ClampPosition(Vector2 targetPosition, float objectPadding)
    {
        float clampedX = Mathf.Clamp(targetPosition.x, _minBounds.x + objectPadding, _maxBounds.x - objectPadding);
        float clampedY = Mathf.Clamp(targetPosition.y, _minBounds.y + objectPadding, _maxBounds.y - objectPadding);
        
        return new Vector2(clampedX, clampedY);
    }

    // Vẽ Gizmos màu xanh để dev thiết kế màn chơi
    private void OnDrawGizmos()
    {
        if (_cam == null) _cam = Camera.main;
        CalculateBounds();

        Gizmos.color = Color.green;
        Vector3 center = new Vector3((_minBounds.x + _maxBounds.x) / 2, (_minBounds.y + _maxBounds.y) / 2, 0);
        Vector3 size = new Vector3(_maxBounds.x - _minBounds.x, _maxBounds.y - _minBounds.y, 1);
        Gizmos.DrawWireCube(center, size);
    }
}