using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource backgroundSource;
    public AudioSource sfxSource;

    public AudioClip background;
    public AudioClip matchCorrect;
    public AudioClip matchIncorrect;
    public AudioClip pickUp;
    public AudioClip victory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        backgroundSource.clip = background;
        backgroundSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
