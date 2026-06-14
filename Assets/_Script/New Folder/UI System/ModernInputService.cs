using UnityEngine;
using UnityEngine.InputSystem;

public class ModernInputService : IInputService
{
    private InputActionAsset _inputAsset;

    public ModernInputService(InputActionAsset inputAsset)
    {
        _inputAsset = inputAsset;
        _inputAsset.Enable();
    }

    public bool GetActionDown(string actionName)
    {
        InputAction action = _inputAsset.FindAction(actionName);
        return action != null && action.WasPressedThisFrame();
    }

    // --- Đã thêm phần Movement cho Modern ---
    public Vector2 GetMovement()
    {
        // Đảm bảo trong InputActionAsset có Action tên là "Move" thuộc kiểu Value (Vector2)
        InputAction moveAction = _inputAsset.FindAction("Move");
        return moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
    }

    public void RebindAction(string actionName, string newBindPath)
    {
        InputAction action = _inputAsset.FindAction(actionName);
        if (action != null)
        {
            action.Disable();
            // Ghi đè binding đầu tiên
            action.ApplyBindingOverride(0, newBindPath); 
            action.Enable();
            Debug.Log($"[Modern Input] Rebound {actionName} to {newBindPath}");
        }
    }

    public string GetCurrentBinding(string actionName)
    {
        InputAction action = _inputAsset.FindAction(actionName);
        return action != null ? action.bindings[0].effectivePath : "None";
    }
}