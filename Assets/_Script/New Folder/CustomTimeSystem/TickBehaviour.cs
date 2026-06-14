using UnityEngine;

public abstract class TickBehaviour : MonoBehaviour, ITickable
{
    private bool _isRegistered;

    protected virtual void OnEnable()
    {
        TryRegister();
    }

    protected virtual void Update()
    {
        if (!_isRegistered)
            TryRegister();
    }

    protected virtual void OnDisable()
    {
        TryUnregister();
    }

    protected virtual void OnDestroy()
    {
        TryUnregister();
    }

    private void TryRegister()
    {
        if (_isRegistered)
            return;

        if (TimeManager.Instance == null)
            return;

        TimeManager.Instance.RegisterTickable(this);
        _isRegistered = true;
    }

    private void TryUnregister()
    {
        if (!_isRegistered)
            return;

        if (TimeManager.Instance != null)
            TimeManager.Instance.UnregisterTickable(this);

        _isRegistered = false;
    }

    public abstract void OnFixedLogicTick(float fixedDeltaTime);
    public abstract void OnVisualUpdate(float interpolationAlpha);
}