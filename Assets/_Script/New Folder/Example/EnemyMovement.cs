using UnityEngine;

public class EnemyMovement : MonoBehaviour, IMover
{
    private Vector2 _currentVelocity;

    public Vector2 Velocity => _currentVelocity;

    void Update()
    {
        // Logic di chuyển của bạn ở đây
        // _currentVelocity = ... 
    }
}
