using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private SoundClip[] soundClips;

    private Dictionary<string, AudioClip> clipDict;

    [System.Serializable]
    public class SoundClip
    {
        public string name;
        public AudioClip clip;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            clipDict = new Dictionary<string, AudioClip>();

            foreach (var sc in soundClips)
            {
                if (!clipDict.ContainsKey(sc.name))
                    clipDict.Add(sc.name, sc.clip);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioSource source, string clipName, float volumeScale = 1f)
    {
        if (clipDict.TryGetValue(clipName, out var clip))
        {
            source.PlayOneShot(clip, volumeScale);
        }
        else
        {
            Debug.LogWarning($"SoundManager: no clip found with name '{clipName}'");
        }
    }
}

//using System.Collections.Generic;
//using UnityEngine;

//public class SoundManager : MonoBehaviour
//{
//    public static SoundManager Instance;

//    [SerializeField] private AudioSource sfxSource;
//    [SerializeField] private SoundClip[] soundClips;

//    private Dictionary<string, AudioClip> clipDict;

//    [System.Serializable]
//    public class SoundClip
//    {
//        public string name;
//        public AudioClip clip;
//    }

//    private void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//            clipDict = new Dictionary<string, AudioClip>();

//            foreach (var sc in soundClips)
//            {
//                if (!clipDict.ContainsKey(sc.name))
//                    clipDict.Add(sc.name, sc.clip);
//            }
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }

//    public void PlaySFX(string clipName, float volumeScale = 1f)
//    {
//        if (clipDict.TryGetValue(clipName, out var clip))
//        {
//            sfxSource.PlayOneShot(clip, volumeScale);
//        }
//        else
//        {
//            Debug.LogWarning($"SoundManager: no clip found with name '{clipName}'");
//        }
//    }
//}