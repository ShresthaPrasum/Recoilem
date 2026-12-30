using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public static SoundPlayer instance;

    private AudioSource source;

    void Awake()
    {
        instance = this;

        source = gameObject.AddComponent<AudioSource>();
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        source.PlayOneShot(clip, volume);
    }
}