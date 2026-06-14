using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ShapeData))]
public class ShapeDataEditor : Editor
{
    private void OnSceneGUI()
    {
        ShapeData shape = (ShapeData)target;

        // Chỉ cho phép kéo khi đang ở chế độ ConvexPolygon
        if (shape.Type != ShapeData.ShapeType.ConvexPolygon) return;

        Vector2[] localVerts = shape.LocalVertices;
        if (localVerts == null || localVerts.Length == 0) return;

        EditorGUI.BeginChangeCheck();
        
        Vector2[] newWorldVerts = new Vector2[localVerts.Length];

        for (int i = 0; i < localVerts.Length; i++)
        {
            // 1. Chuyển điểm từ Local sang World để hiển thị Handle
            Vector3 worldPos = shape.transform.TransformPoint(localVerts[i]);

            // 2. Tạo một nút kéo (FreeMoveHandle) tại vị trí đó
            float size = HandleUtility.GetHandleSize(worldPos) * 0.05f;
            var fmh_30_17_639103994318236611 = Quaternion.identity; Vector3 newWorldPos = Handles.FreeMoveHandle(
                worldPos, 
                size, 
                Vector3.zero, 
                Handles.DotHandleCap
            );

            // 3. Nếu người dùng kéo, chuyển ngược vị trí mới từ World về Local
            if (worldPos != newWorldPos)
            {
                localVerts[i] = shape.transform.InverseTransformPoint(newWorldPos);
            }
        }

        // 4. Nếu có thay đổi, đánh dấu Object là "Dirty" để Unity lưu lại
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(shape, "Edit Shape Vertices");
            shape.MarkDirty(); // Gọi hàm của bạn để cập nhật cache
            EditorUtility.SetDirty(shape);
        }
    }
}