using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UnityAnimatorService : MonoBehaviour, IAnimatorService
{
    private Animator _animator;
    private void Awake() => _animator = GetComponent<Animator>();

    public void PlayAnimation(string[] animationNames)
    {
        if (animationNames == null || animationNames.Length == 0) return;

        string animToPlay = (animationNames.Length == 1) 
            ? animationNames[0] 
            : animationNames[Random.Range(0, animationNames.Length)];

        if (!string.IsNullOrEmpty(animToPlay))
            _animator.CrossFade(animToPlay, 0.1f); // Chuyển cảnh mượt 0.1s
    }
}

[RequireComponent(typeof(AudioSource))]
public class UnityAudioService : MonoBehaviour, IAudioService
{
    private AudioSource _audioSource;
    private void Awake() => _audioSource = GetComponent<AudioSource>();

    public void PlaySound(AudioClip clip)
    {
        if (clip != null) _audioSource.PlayOneShot(clip);
    }
}
