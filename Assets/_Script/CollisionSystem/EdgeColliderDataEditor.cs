using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(EdgeColliderData))]
public class EdgeColliderDataEditor : Editor
{
    private void OnSceneGUI()
    {
        EdgeColliderData edge = (EdgeColliderData)target;
        Event guiEvent = Event.current;

        Handles.BeginGUI();
        GUILayout.BeginArea(new Rect(10, 10, 320, 95), "Edge Collider Editor", GUI.skin.window);
        GUILayout.Label("• Kéo các nút tròn để Di Chuyển đỉnh.");
        GUILayout.Label("• Giữ [SHIFT] + Click Chuột Trái để THÊM đỉnh mới.");
        GUILayout.Label("• Giữ [CTRL] + Click Chuột Trái vào nút để XÓA đỉnh.");
        GUILayout.EndArea();
        Handles.EndGUI();

        if (edge.LocalPoints == null) edge.LocalPoints = new Vector2[0];
        Vector2[] localPoints = edge.LocalPoints;

        // 1. CHỨC NĂNG THÊM ĐỈNH
        if (guiEvent.type == EventType.MouseDown && guiEvent.button == 0 && guiEvent.shift)
        {
            Plane plane = new Plane(edge.transform.forward, edge.transform.position);
            Ray ray = HandleUtility.GUIPointToWorldRay(guiEvent.mousePosition);

            if (plane.Raycast(ray, out float distance))
            {
                Vector3 worldHit = ray.GetPoint(distance);
                Vector2 localHit = edge.transform.InverseTransformPoint(worldHit);

                Undo.RecordObject(edge, "Add Edge Point");
                
                List<Vector2> pointsList = new List<Vector2>(localPoints);
                pointsList.Add(localHit);
                edge.LocalPoints = pointsList.ToArray();

                EditorUtility.SetDirty(edge);

                EdgeGridSync sync = edge.GetComponent<EdgeGridSync>();
                if (sync != null) sync.SyncRuntime(); // Cập nhật Grid không cần tham số

                guiEvent.Use();
                return;
            }
        }

        if (localPoints.Length == 0) return;

        EditorGUI.BeginChangeCheck();

        // 2. CHỨC NĂNG DI CHUYỂN VÀ XÓA ĐỈNH
        for (int i = 0; i < localPoints.Length; i++)
        {
            Vector3 worldPos = edge.transform.TransformPoint(localPoints[i]);
            float size = HandleUtility.GetHandleSize(worldPos) * 0.05f;

            if (guiEvent.type == EventType.MouseDown && guiEvent.button == 0 && guiEvent.control)
            {
                float screenClickDist = HandleUtility.DistanceToCircle(worldPos, size);
                if (screenClickDist < 10f)
                {
                    Undo.RecordObject(edge, "Remove Edge Point");
                    
                    List<Vector2> pointsList = new List<Vector2>(localPoints);
                    pointsList.RemoveAt(i);
                    edge.LocalPoints = pointsList.ToArray();

                    EditorUtility.SetDirty(edge);

                    EdgeGridSync sync = edge.GetComponent<EdgeGridSync>();
                    if (sync != null) sync.SyncRuntime(); // Cập nhật Grid

                    guiEvent.Use();
                    break;
                }
            }

            Handles.color = guiEvent.control ? Color.red : 
                            (Selection.activeGameObject == edge.gameObject ? Color.yellow : Color.cyan);

            Vector3 newWorldPos = Handles.FreeMoveHandle(
                worldPos,
                size,
                Vector3.zero,
                Handles.DotHandleCap
            );

            if (worldPos != newWorldPos)
            {
                localPoints[i] = edge.transform.InverseTransformPoint(newWorldPos);
            }
        }

        // 3. ĐỒNG BỘ KHI CÓ THAY ĐỔI
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(edge, "Edit Edge Vertices");
            edge.LocalPoints = localPoints;
            EditorUtility.SetDirty(edge);

            EdgeGridSync sync = edge.GetComponent<EdgeGridSync>();
            if (sync != null) sync.SyncRuntime();
        }

        if (guiEvent.keyCode == KeyCode.LeftControl || guiEvent.keyCode == KeyCode.LeftShift)
        {
            SceneView.RepaintAll();
        }
    }
}