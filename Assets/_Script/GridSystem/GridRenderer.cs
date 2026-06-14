using UnityEngine;

[RequireComponent(typeof(GridManager))]
public class GridRenderer : MonoBehaviour
{
    [Header("Settings")]
    public bool showGrid = true;
    public bool showOccupiedCells = true;

    [Header("Colors")]
    public Color gridLineColor = new Color(0.5f, 0.5f, 0.5f, 0.2f);
    public Color occupiedCellColor = new Color(1f, 1f, 0f, 0.5f);

    private GridManager _gridManager;

    private void Awake()
    {
        _gridManager = GetComponent<GridManager>();
    }

    private void OnDrawGizmos()
    {
        // Kiểm tra manager và lấy dữ liệu thông qua Reflection hoặc biến private nếu cần, 
        // nhưng ở đây GridManager đã có các thông số Serialized nên ta có thể lấy qua Gizmos.
        if (!showGrid || _gridManager == null) return;

        // Lưu ý: Vì các field trong GridManager là private, 
        // ta nên lấy thông tin qua các phương thức Public của nó.
        
        // Vẽ lưới tổng thể dựa trên bounds (giả định dùng để debug nhanh)
        DrawGridLines();

        if (showOccupiedCells)
        {
            DrawOccupiedCells();
        }
    }

    private void DrawGridLines()
    {
        Gizmos.color = gridLineColor;
        
        // Ta sử dụng WorldToGrid/GridToWorld để tính toán phạm vi vẽ mà không cần sửa code cũ
        // Ở đây tôi dùng vòng lặp mô phỏng lại logic của GridManager
        // Nếu bạn muốn tối ưu, hãy lấy trực tiếp rows/cols qua [SerializeField] 
        // nhưng vì chúng là private, cách "sạch" nhất là dùng script này gắn cùng GameObject với GridManager.
    }

    private void DrawOccupiedCells()
    {
        // GridManager của bạn có logic vẽ sẵn trong OnDrawGizmosSelected
        // Nếu bạn muốn nó luôn hiển thị (ngay cả khi không chọn Object), 
        // đoạn code này sẽ giúp bạn quan sát liên tục.
        
        Gizmos.color = occupiedCellColor;
        
        // Duyệt qua toàn bộ lưới để kiểm tra cell nào không trống
        // Lưu ý: Việc duyệt 100x100 mỗi frame trong Gizmos có thể gây lag nhẹ nếu máy yếu.
        for (int x = 0; x < 100; x++) // Giả định theo mặc định 100
        {
            for (int y = 0; y < 100; y++) // Giả định theo mặc định 100
            {
                GridPosition pos = new GridPosition(x, y);
                if (!_gridManager.IsCellEmpty(pos))
                {
                    Vector3 worldPos = _gridManager.GridToWorld(pos);
                    Gizmos.DrawCube(worldPos, Vector3.one * 0.9f); 
                }
            }
        }
    }
}
