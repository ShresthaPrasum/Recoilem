using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public static SoundPlayer instance;

    private AudioSource source;

    private AudioSource musicSource;

    void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;

    }


    public void Play(AudioClip clip, float volume = 1f)
    {
        source.PlayOneShot(clip, volume);
    }

    public void PlayMusic(AudioClip clip, float volume = 0.5f)
    {
        if(musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }
        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.Play();
        
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}