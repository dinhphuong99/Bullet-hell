using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StateFeedback
{
    [Tooltip("Tên các Animation State trong Animator. Để trống nếu không muốn phát anim.")]
    public string[] animationStateNames;
    
    [Tooltip("Thư viện âm thanh tương ứng. Để trống nếu không muốn phát audio.")]
    public AudioLibrarySO audioLibrary;

    public void Execute(IAnimatorService animService, IAudioService audioService)
    {
        // Chỉ chạy animation nếu có dữ liệu và service hợp lệ
        if (animService != null && animationStateNames != null && animationStateNames.Length > 0)
        {
            animService.PlayAnimation(animationStateNames);
        }

        // Chỉ chạy audio nếu có library và service hợp lệ
        if (audioService != null && audioLibrary != null)
        {
            AudioClip clip = audioLibrary.GetRandomClip();
            if (clip != null) audioService.PlaySound(clip);
        }
    }
}

[Serializable]
public struct StateFeedbackMapping
{
    public CharacterState state;
    public StateFeedback feedback;
}

[CreateAssetMenu(fileName = "NewCharacterProfile", menuName = "Feedback System/Character Profile")]
public class CharacterProfileSO : ScriptableObject
{
    [SerializeField] private List<StateFeedbackMapping> feedbacks;
    private Dictionary<CharacterState, StateFeedback> _cache;

    public StateFeedback GetFeedback(CharacterState state)
    {
        if (_cache == null)
        {
            _cache = new Dictionary<CharacterState, StateFeedback>();
            foreach (var m in feedbacks) if (!_cache.ContainsKey(m.state)) _cache.Add(m.state, m.feedback);
        }
        return _cache.TryGetValue(state, out var f) ? f : null;
    }
}
