// TimeManager.cs
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField, Min(0)] private int maxTicksPerFrame = 5;

    private double _accumulator;
    private bool _isSimulating;

    private readonly List<ITickable> _tickables = new List<ITickable>(1024);
    private readonly HashSet<ITickable> _registeredSet = new HashSet<ITickable>();
    private readonly List<ITickable> _pendingAdd = new List<ITickable>();
    private readonly List<ITickable> _pendingRemove = new List<ITickable>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        float unscaledDt = Time.unscaledDeltaTime;

        CustomTime.Global.UpdateChannel(unscaledDt, false, false);
        CustomTime.Gameplay.UpdateChannel(unscaledDt, CustomTime.isPaused, CustomTime.isRewinding);
        CustomTime.UI.UpdateChannel(unscaledDt, false, false);

        FlushPendingChanges();
        RemoveDeadTickables();

        if (CustomTime.isPaused || CustomTime.isRewinding)
        {
            CustomTime.interpolationAlpha = 0f;
            UpdateVisuals(0f);
            return;
        }

        _accumulator += CustomTime.Gameplay.DeltaTime;

        int tickCount = 0;
        _isSimulating = true;

        while (_accumulator >= CustomTime.FixedDeltaTime && tickCount < maxTicksPerFrame)
        {
            float dt = CustomTime.fixedDeltaTimeFloat;

            for (int i = 0; i < _tickables.Count; i++)
            {
                ITickable tickable = _tickables[i];
                if (!IsTickableActive(tickable))
                    continue;

                tickable.OnFixedLogicTick(dt);
            }

            _accumulator -= CustomTime.FixedDeltaTime;
            tickCount++;

            FlushPendingChanges();
            RemoveDeadTickables();
        }

        _isSimulating = false;

        FlushPendingChanges();
        RemoveDeadTickables();

        CustomTime.interpolationAlpha = (float)(_accumulator / CustomTime.FixedDeltaTime);
        UpdateVisuals(CustomTime.interpolationAlpha);
    }

    public void RegisterTickable(ITickable tickable)
    {
        if (tickable == null || IsDeadUnityObject(tickable))
            return;

        if (_registeredSet.Contains(tickable) || _pendingAdd.Contains(tickable))
            return;

        if (_pendingRemove.Remove(tickable))
            return;

        _pendingAdd.Add(tickable);
    }

    public void UnregisterTickable(ITickable tickable)
    {
        if (tickable == null || IsDeadUnityObject(tickable))
            return;

        if (_pendingAdd.Remove(tickable))
            return;

        if (!_registeredSet.Contains(tickable))
            return;

        if (!_pendingRemove.Contains(tickable))
            _pendingRemove.Add(tickable);
    }

    private void UpdateVisuals(float alpha)
    {
        for (int i = 0; i < _tickables.Count; i++)
        {
            ITickable tickable = _tickables[i];
            if (!IsTickableActive(tickable))
                continue;

            tickable.OnVisualUpdate(alpha);
        }
    }

    private void FlushPendingChanges()
    {
        if (_pendingRemove.Count > 0)
        {
            for (int i = 0; i < _pendingRemove.Count; i++)
            {
                ITickable tickable = _pendingRemove[i];
                _registeredSet.Remove(tickable);
                _tickables.Remove(tickable);
            }

            _pendingRemove.Clear();
        }

        if (_pendingAdd.Count > 0)
        {
            for (int i = 0; i < _pendingAdd.Count; i++)
            {
                ITickable tickable = _pendingAdd[i];

                if (tickable == null || IsDeadUnityObject(tickable))
                    continue;

                if (_registeredSet.Add(tickable))
                    _tickables.Add(tickable);
            }

            _pendingAdd.Clear();
        }
    }

    private void RemoveDeadTickables()
    {
        for (int i = _tickables.Count - 1; i >= 0; i--)
        {
            ITickable tickable = _tickables[i];
            if (tickable == null || IsDeadUnityObject(tickable))
            {
                _registeredSet.Remove(tickable);
                _tickables.RemoveAt(i);
            }
        }
    }

    private static bool IsTickableActive(ITickable tickable)
    {
        if (tickable == null)
            return false;

        if (tickable is Behaviour behaviour)
        {
            if (behaviour == null)
                return false;

            return behaviour.isActiveAndEnabled;
        }

        return true;
    }

    private static bool IsDeadUnityObject(ITickable tickable)
    {
        return tickable is UnityEngine.Object unityObject && unityObject == null;
    }
}