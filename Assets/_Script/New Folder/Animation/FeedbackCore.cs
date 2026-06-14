using UnityEngine;

public enum CharacterState { Idle, Move, Hit, Die }

public interface IAnimatorService
{
    // Nhận vào mảng để xử lý cả trường hợp 1 hoặc nhiều animation
    void PlayAnimation(string[] animationNames);
}

public interface IAudioService
{
    void PlaySound(AudioClip clip);
}
