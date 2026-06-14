using UnityEngine;

public interface IInputProvider
{
    // Hàm yêu cầu trả về hướng di chuyển (Vector2)
    Vector2 GetMovementDirection();
}