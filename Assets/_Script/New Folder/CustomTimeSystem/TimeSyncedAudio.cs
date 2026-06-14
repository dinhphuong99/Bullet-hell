// TimeSyncedAudio.cs
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class TimeSyncedAudio : MonoBehaviour
{
    private AudioSource _audioSource;
    private float _originalPitch;
    private bool _pausedBySystem;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _originalPitch = _audioSource.pitch;
    }

    private void Update()
    {
        if (CustomTime.isPaused)
        {
            if (!_pausedBySystem && _audioSource.isPlaying)
            {
                _audioSource.Pause();
                _pausedBySystem = true;
            }

            return;
        }

        if (_pausedBySystem)
        {
            _audioSource.UnPause();
            _pausedBySystem = false;
        }

        float targetPitch = _originalPitch * CustomTime.Gameplay.TimeScale;
        _audioSource.pitch = Mathf.Max(0.01f, targetPitch);
    }
}