using UnityEngine;

public class CharacterFeedbackController : MonoBehaviour
{
    [SerializeField] private CharacterProfileSO profile;

    private IAnimatorService _animatorService;
    private IAudioService _audioService;

    private void Awake()
    {
        _animatorService = GetComponent<IAnimatorService>();
        _audioService = GetComponent<IAudioService>();
    }

    /// <summary>
    /// API duy nhất để gọi từ bên ngoài
    /// </summary>
    public void PlayFeedback(CharacterState state)
    {
        if (profile == null) return;

        var feedback = profile.GetFeedback(state);
        feedback?.Execute(_animatorService, _audioService);
    }
}
