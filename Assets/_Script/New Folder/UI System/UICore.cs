using UnityEngine;
using System;

// Trừu tượng hóa hệ thống Input (DIP)
public interface IInputService
{
    bool GetActionDown(string actionName);
    Vector2 GetMovement(); // Đã thêm phương thức lấy hướng di chuyển
    void RebindAction(string actionName, string newBindPath);
    string GetCurrentBinding(string actionName);
}

// Trừu tượng hóa một màn hình UI (ISP)
public interface IUIView
{
    void Show();
    void Hide();
    bool IsActive { get; }
}
