using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAudioLibrary", menuName = "Feedback System/Audio Library")]
public class AudioLibrarySO : ScriptableObject
{
    [SerializeField] private List<AudioClip> clips;
    private int _lastPlayedIndex = -1;

    public AudioClip GetRandomClip()
    {
        if (clips == null || clips.Count == 0) return null;
        
        // Nếu chỉ có 1 clip, trả về ngay lập tức
        if (clips.Count == 1) return clips[0];

        // Thuật toán chống lặp (Non-repeating random)
        int randomIndex = Random.Range(0, clips.Count);
        while (randomIndex == _lastPlayedIndex)
        {
            randomIndex = Random.Range(0, clips.Count);
        }
        
        _lastPlayedIndex = randomIndex;
        return clips[randomIndex];
    }
}
