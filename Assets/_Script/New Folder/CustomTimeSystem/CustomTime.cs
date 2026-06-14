// CustomTime.cs
using UnityEngine;

public static class CustomTime
{
    public static TimeChannel Global { get; private set; } = new TimeChannel();
    public static TimeChannel Gameplay { get; private set; } = new TimeChannel();
    public static TimeChannel UI { get; private set; } = new TimeChannel();

    public const double FixedDeltaTime = 1.0 / 60.0;
    public static float fixedDeltaTimeFloat => (float)FixedDeltaTime;

    public static float interpolationAlpha { get; internal set; }

    public static bool isPaused { get; set; }
    public static bool isRewinding { get; set; }

    public static float unscaledDeltaTime => Time.unscaledDeltaTime;

    public static float deltaTime => Gameplay.DeltaTime;
    public static float time => Gameplay.TotalTime;

    public static float timeScale
    {
        get => Gameplay.TimeScale;
        set => Gameplay.TimeScale = value;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Global = new TimeChannel();
        Gameplay = new TimeChannel();
        UI = new TimeChannel();

        interpolationAlpha = 0f;
        isPaused = false;
        isRewinding = false;
    }
}