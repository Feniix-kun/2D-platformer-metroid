using UnityEngine;
using UnityEngine.Audio;

public class PlayerSoundEvents : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    public void PlayFootstepSound()
    {
        SoundManager.Instance.PlaySFX(audioSource, "PlayerFootstep", 0.7f);
    }

    public void PlayJumpSound()
    {
        SoundManager.Instance.PlaySFX(audioSource, "Jump", 1f);
    }

    public void PlayAttackSound()
    {
        SoundManager.Instance.PlaySFX(audioSource, "PlayerAttack", 0.7f);
    }
    public void PlayHitSound()
    {
        SoundManager.Instance.PlaySFX(audioSource, "PlayerAttack", 0.7f);
    }
}
