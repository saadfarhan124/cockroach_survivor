using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Clips")]
    public AudioClip musicLoop;
    public AudioClip stompSound;
    public AudioClip crumbSound;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        PlayMusic();
    }

    public void PlayMusic()
    {
        if (musicSource == null || musicLoop == null) return;

        musicSource.clip = musicLoop;
        musicSource.Play();
    }

    public void PlayStomp()
    {
        if (sfxSource == null || stompSound == null) return;

        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(stompSound);
    }

    public void PlayCrumb()
    {
        if (sfxSource == null || crumbSound == null) return;

        sfxSource.pitch = Random.Range(0.95f, 1.05f);
        sfxSource.PlayOneShot(crumbSound);
    }
}