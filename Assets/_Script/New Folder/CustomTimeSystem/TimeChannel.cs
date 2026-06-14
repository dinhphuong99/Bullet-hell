// TimeChannel.cs
using UnityEngine;

public sealed class TimeChannel
{
    public float TimeScale { get; set; } = 1f;

    private double _totalTimeDouble;

    public float DeltaTime { get; private set; }
    public float TotalTime => (float)_totalTimeDouble;

    public void UpdateChannel(float unscaledDelta, bool isPaused, bool isRewinding)
    {
        if (isPaused)
        {
            DeltaTime = 0f;
            return;
        }

        DeltaTime = unscaledDelta * TimeScale;

        if (isRewinding)
        {
            _totalTimeDouble -= DeltaTime;
            if (_totalTimeDouble < 0d)
                _totalTimeDouble = 0d;
        }
        else
        {
            _totalTimeDouble += DeltaTime;
        }
    }

    public void ResetTime()
    {
        _totalTimeDouble = 0d;
        DeltaTime = 0f;
        TimeScale = 1f;
    }
}
