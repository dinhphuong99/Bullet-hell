using UnityEngine;

public class PlayerInput : MonoBehaviour, IInputProvider
{
    public Vector2 GetMovementDirection()
    {
        // 1. Lấy service hiện tại từ UIManager
        IInputService inputService = UIManager.Instance.GetInputService();

        // Kiểm tra an toàn phòng trường hợp UIManager hoặc InputService chưa khởi tạo
        if (inputService == null) 
        {
            return Vector2.zero;
        }

        // 2. Lấy hướng di chuyển thông qua Interface
        Vector2 direction = inputService.GetMovement();

        // 3. Chuẩn hóa vector để đi chéo không bị nhanh hơn
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        return direction;
    }
}