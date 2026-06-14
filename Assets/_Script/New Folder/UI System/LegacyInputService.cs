using System.Collections.Generic;
using UnityEngine;

public class LegacyInputService : IInputService
{
    // Lưu trữ key bind, cho phép thay đổi lúc runtime
    private Dictionary<string, KeyCode> _keyBinds = new Dictionary<string, KeyCode>()
    {
        { "Submit", KeyCode.Return },
        { "Cancel", KeyCode.Escape },
        { "Inventory", KeyCode.I }
    };

    public bool GetActionDown(string actionName)
    {
        if (_keyBinds.TryGetValue(actionName, out KeyCode key))
        {
            return Input.GetKeyDown(key);
        }
        return false;
    }

    // --- Đã thêm phần Movement cho Legacy ---
    public Vector2 GetMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        return new Vector2(moveX, moveY);
    }

    public void RebindAction(string actionName, string newBindPath)
    {
        if (System.Enum.TryParse(newBindPath, out KeyCode newKey))
        {
            _keyBinds[actionName] = newKey;
            Debug.Log($"[Legacy Input] Rebound {actionName} to {newKey}");
        }
    }

    public string GetCurrentBinding(string actionName)
    {
        return _keyBinds.TryGetValue(actionName, out KeyCode key) ? key.ToString() : "None";
    }
}