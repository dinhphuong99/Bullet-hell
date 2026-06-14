using UnityEngine;

public class AudioService : MonoBehaviour
{
    private const string VOL_KEY = "musicVolume";
    
    private void Start()
    {
        // Load ngay từ đầu game
        float savedVol = PlayerPrefs.GetFloat(VOL_KEY, 1f);
        SetVolume(savedVol);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VOL_KEY, volume);
    }

    public float GetVolume() => PlayerPrefs.GetFloat(VOL_KEY, 1f);
}