// TimeSyncedAnimator.cs
using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class TimeSyncedAnimator : MonoBehaviour
{
    private Animator _animator;

    [SerializeField] private float baseSpeed = 1f;
    [SerializeField] private bool ignorePause = false;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (ignorePause)
        {
            _animator.speed = baseSpeed * CustomTime.Global.TimeScale;
            return;
        }

        if (CustomTime.isPaused)
        {
            _animator.speed = 0f;
            return;
        }

        _animator.speed = baseSpeed * CustomTime.Gameplay.TimeScale;
    }
}