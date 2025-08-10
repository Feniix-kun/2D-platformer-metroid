using UnityEngine;
using UnityEngine.Audio;

public class EnemySoundEvents : MonoBehaviour
{
    public string attackSoundName;
    public string stepSoundName;
    public string deathSoundName;
    public string hitSoundName;
    [SerializeField] private AudioSource audioSource;


    public void PlayAttackSound(float volume = 0.7f)
    {
        SoundManager.Instance.PlaySFX(audioSource, attackSoundName, volume);
    }

    public void PlayStepSound(float volume = 0.7f)
    {
        if (GetComponent<Renderer>().isVisible)
        {
            SoundManager.Instance.PlaySFX(audioSource, stepSoundName, volume);
        }
        //SoundManager.Instance.PlaySFX(stepSoundName, volume);
    }

    public void PlayDeathSound(float volume = 0.7f)
    {
        SoundManager.Instance.PlaySFX(audioSource, deathSoundName, volume);
    }

    public void PlayHitSound(float volume = 0.7f)
    {
        SoundManager.Instance.PlaySFX(audioSource, hitSoundName, volume);
    }
}
