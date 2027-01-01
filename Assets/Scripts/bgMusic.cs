using UnityEngine;

public class bgMusic : MonoBehaviour
{
    public AudioClip bgm;
    public float volume = 0.4f;

    void Start()
    {
        SoundPlayer.instance?.PlayMusic(bgm, volume);
    }
}